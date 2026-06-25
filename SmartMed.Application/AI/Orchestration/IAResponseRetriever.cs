//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using SmartMed.Application.AI.Models;
//using SmartMed.Application.Configuration.Database;
//using SmartMed.Application.Models.Intelligence;
//using System.Text.Json;

//namespace SmartMed.Application.AI.Orchestration
//{
//    /// <summary>
//    /// Orchestrateur IA principal pour retrouver une réponse médicale pertinente à partir d’un prompt utilisateur.
//    /// Combine recherche exacte, vectorielle et Deep Learning.
//    /// </summary>
//    public class IAResponseRetriever
//    {
//        private readonly IDbContextFactory<SmartMedIA_IntelligenceContext> _dbFactory;
//        private readonly ILogger<IAResponseRetriever> _logger;

//        // Injection du contexte EF Core et du logger
//        public IAResponseRetriever(IDbContextFactory<SmartMedIA_IntelligenceContext> dbFactory, ILogger<IAResponseRetriever> logger)
//        {
//            _dbFactory = dbFactory;
//            _logger = logger;
//        }

//        /// <summary>
//        /// Recherche principale : tente d’abord une correspondance exacte, puis fallback IA vectorielle et DL.
//        /// </summary>
//        /// <summary>
//        /// Recherche globale enrichie : base, Deep Learning, vectoriel. Retourne tous les détails métier.
//        /// </summary>
//        public async Task<IAMedicalCaseDetails?> ChercherReponseAvecDetailsAsync(string prompt)
//        {
//            await using var db = _dbFactory.CreateDbContext();

//            IAMedicalCase? cas = await db.IA_MedicalCases
//                .Where(c => c.Symptomes == prompt && c.Valide)
//                .OrderByDescending(c => c.Id)
//                .FirstOrDefaultAsync();

//            string? diagnostic = cas?.Diagnostic?.Trim();
//            string? recommandation = cas?.Recommandation?.Trim();
//            DateTime timestamp = cas?.Timestamp ?? DateTime.UtcNow;

//            // 🔁 Fallback si aucun cas ou diagnostic invalide
//            if (cas == null || string.IsNullOrWhiteSpace(diagnostic) || diagnostic == "⚠️ Réponse vide ou non structurée." || diagnostic.Length < 10)
//            {
//                _logger.LogInformation("🔎 Aucun cas valide trouvé, tentative IA avancée...");

//                diagnostic = await ChercherReponseParApprentissageProfondAsync(prompt);
//                if (!string.IsNullOrWhiteSpace(diagnostic))
//                {
//                    _logger.LogInformation("✅ Réponse trouvée via Deep Learning.");
//                    recommandation = "Recommandation IA (DL)";
//                }
//                else
//                {
//                    diagnostic = await ChercherReponseParMatchingVectorielAsync(prompt);
//                    if (!string.IsNullOrWhiteSpace(diagnostic))
//                    {
//                        _logger.LogInformation("✅ Réponse trouvée via matching vectoriel.");
//                        recommandation = "Recommandation IA (vectoriel)";
//                    }
//                    else
//                    {
//                        _logger.LogWarning("❌ Aucun résultat trouvé via IA avancée.");
//                        return null;
//                    }
//                }

//                timestamp = DateTime.UtcNow;
//            }

//            // 📊 Calcul intelligent du score et de la maturité
//            var score = diagnostic.Length / 10;
//            var bonus = recommandation?.Length > 50 ? 10 : 5;
//            var maturite = Math.Min(100, score + bonus);

//            // 🧠 Extraction des mots médicaux
//            var mots = ExtraireMotsMedicaux(diagnostic);

//            // 🩺 Déduction de la spécialité dominante
//            var specialite = mots
//                .Select(DéduireSpecialite)
//                .Where(s => s != "Général")
//                .GroupBy(s => s)
//                .OrderByDescending(g => g.Count())
//                .Select(g => g.Key)
//                .FirstOrDefault() ?? "Général";

//            return new IAMedicalCaseDetails
//            {
//                Diagnostic = diagnostic,
//                Recommandation = recommandation,
//                Score = score,
//                Maturite = maturite,
//                Timestamp = timestamp,
//                Specialite = specialite,
//                MotsMedicaux = mots
//            };
//        }


//        /// <summary>
//        /// Recherche IA par similarité vectorielle (embedding) + scoring métier.
//        /// </summary>
//        public async Task<string?> ChercherReponseParApprentissageProfondAsync(string prompt)
//        {
//            await using var db = _dbFactory.CreateDbContext();

//            // Vectorisation du prompt via moteur IA
//            var promptEmbedding = await VectoriserAsync(prompt);
//            if (promptEmbedding == null || !promptEmbedding.Any())
//            {
//                _logger.LogWarning("⚠️ Embedding du prompt vide ou invalide.");
//                return null;
//            }

//            // Sélection des cas vectorisés valides
//            var casVectorisés = await db.IA_MedicalCases
//                .Where(c => c.Valide && c.EmbeddingVector != null && c.EmbeddingVector.Count == promptEmbedding.Count)
//                .ToListAsync();

//            if (!casVectorisés.Any())
//            {
//                _logger.LogInformation("🔎 Aucun cas vectorisé trouvé.");
//                return null;
//            }

//            // Calcul parallèle du score métier + similarité cosinus
//            var casScores = await Task.WhenAll(
//                casVectorisés.Select(async c => new
//                {
//                    Cas = c,
//                    Similarite = CosineSimilarity(promptEmbedding, c.EmbeddingVector),
//                    Score = await CalculerScoreAsync(c.Diagnostic, c.Recommandation)
//                })
//            );

//            var meilleur = casScores.FirstOrDefault();

//            // Seuils de pertinence et maturité
//            if (meilleur == null || meilleur.Similarite < 0.75 || meilleur.Score < 80)
//            {
//                _logger.LogInformation("⚠️ Aucun cas suffisamment pertinent ou mature.");
//                return null;
//            }

//            _logger.LogInformation("✅ Cas DL trouvé avec Similarité={Sim}, Score={Score}", meilleur.Similarite, meilleur.Score);
//            return meilleur.Cas.Diagnostic;
//        }

//        /// <summary>
//        /// Recherche IA par matching lexical sur les symptômes (mots-clés).
//        /// </summary>
//        public async Task<string?> ChercherReponseParMatchingVectorielAsync(string prompt)
//        {
//            await using var db = _dbFactory.CreateDbContext();

//            // Extraction des mots-clés significatifs du prompt
//            var motsCles = prompt.ToLower()
//                .Split(new[] { ' ', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
//                .Where(m => m.Length > 3)
//                .Distinct()
//                .ToList();

//            // Sélection des cas contenant au moins 2 mots-clés
//            var casSimilaires = await db.IA_MedicalCases
//                .Where(c => c.Valide && motsCles.Count(m => c.Symptomes.ToLower().Contains(m)) >= 2)
//                .ToListAsync();

//            if (!casSimilaires.Any())
//            {
//                _logger.LogInformation("🔎 Aucun cas contextuel trouvé.");
//                return null;
//            }

//            // Calcul parallèle du score métier + nombre de mots communs
//            var casAvecScores = await Task.WhenAll(
//                casSimilaires.Select(async c =>
//                {
//                    var score = await CalculerScoreAsync(c.Diagnostic, c.Recommandation);
//                    var motsCommuns = motsCles.Count(m => c.Symptomes.ToLower().Contains(m));
//                    return new
//                    {
//                        Cas = c,
//                        Score = score,
//                        MotsCommuns = motsCommuns
//                    };
//                })
//            );

//            // Sélection du cas le plus pertinent
//            var meilleur = casAvecScores
//                .OrderByDescending(x => x.Score + x.MotsCommuns * 5)
//                .FirstOrDefault();

//            if (meilleur == null || meilleur.Score < 80)
//            {
//                _logger.LogInformation("⚠️ Cas trop faible ou trop éloigné.");
//                return null;
//            }

//            _logger.LogInformation("✅ Cas vectoriel trouvé avec Score={Score}, MotsCommuns={Mots}", meilleur.Score, meilleur.MotsCommuns);
//            return meilleur.Cas.Diagnostic;
//        }

//        /// <summary>
//        /// Calcule la similarité cosinus entre deux vecteurs de même dimension.
//        /// Utilisé pour comparer le prompt vectorisé avec les cas médicaux vectorisés.
//        /// </summary>
//        private float CosineSimilarity(List<float> v1, List<float> v2)
//        {
//            // Vérifie que les vecteurs ont la même taille
//            if (v1.Count != v2.Count) return 0;

//            float dot = 0, norm1 = 0, norm2 = 0;

//            // Produit scalaire et calcul des normes
//            for (int i = 0; i < v1.Count; i++)
//            {
//                dot += v1[i] * v2[i];         // Produit croisé
//                norm1 += v1[i] * v1[i];       // Somme des carrés pour v1
//                norm2 += v2[i] * v2[i];       // Somme des carrés pour v2
//            }

//            // Retourne la similarité cosinus
//            return dot / (MathF.Sqrt(norm1) * MathF.Sqrt(norm2));
//        }
//        /// <summary>
//        /// Calcule un score métier basé sur le contenu du diagnostic et de la recommandation.
//        /// Enrichit dynamiquement le lexique médical JSON.
//        /// </summary>
//        private async Task<int> CalculerScoreAsync(string? diagnostic, string? recommandation)
//        {
//            if (string.IsNullOrWhiteSpace(diagnostic)) return 0;

//            // Extraction des mots médicaux du diagnostic
//            var motsMedicaux = ExtraireMotsMedicaux(diagnostic);

//            // Bonus métier : chaque mot médical ajoute 5 points
//            var bonusMedicaux = motsMedicaux.Count * 5;

//            // Enregistrement dynamique dans le fichier JSON
//            foreach (var mot in motsMedicaux)
//            {
//                await AjouterMotMedicalAsync(mot, "Data/lexique_medical_fr.json");
//            }

//            // Bonus sur la recommandation selon sa longueur
//            var bonusReco = string.IsNullOrWhiteSpace(recommandation) ? 0 : recommandation.Length > 50 ? 10 : 5;

//            // Score final plafonné à 100
//            return Math.Min(100, (diagnostic.Length / 10) + bonusMedicaux + bonusReco);
//        }
//        /// <summary>
//        /// Extrait les mots médicaux d’un texte en se basant sur un lexique, des suffixes et des préfixes.
//        /// </summary>
//        private List<string> ExtraireMotsMedicaux(string texte)
//        {
//            if (string.IsNullOrWhiteSpace(texte)) return new();

//            // Découpe du texte en mots distincts
//            var mots = texte
//                .Split(new[] { ' ', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
//                .Select(m => m.ToLowerInvariant().Trim())
//                .Distinct();

//            // Lexique statique de mots médicaux
//            var lexique = new[] {
//                    "infection", "fièvre", "douleur", "traitement", "urgence", "repos", "symptômes",
//                    "bactérien", "viral", "toux", "nausée", "vomissement", "vertige", "abcès", "ulcère",
//                    "tachycardie", "hépatite", "névralgie", "eczéma", "grippe", "sida", "coma", "kyste"
//                };

//            // Suffixes et préfixes médicaux pour détection heuristique
//            var suffixes = new[] { "ite", "ose", "algie", "émie", "ome", "pathie", "rrhée", "ectomie", "scopie", "graphie", "tomie" };
//            var prefixes = new[] { "cardio", "neuro", "dermat", "gastro", "hépat", "rénal", "onco", "gyneco", "pneumo", "psych", "immun" };

//            // Filtrage des mots médicaux détectés
//            return mots.Where(m =>
//                lexique.Contains(m) ||
//                suffixes.Any(s => m.EndsWith(s)) ||
//                prefixes.Any(p => m.StartsWith(p))
//            ).ToList();
//        }

//        /// <summary>
//        /// Ajoute un mot médical au fichier JSON s’il n’existe pas encore.
//        /// Crée le dossier et le fichier si nécessaire.
//        /// </summary>
//        public async Task AjouterMotMedicalAsync(string mot, string cheminFichier)
//        {
//            mot = mot.ToLowerInvariant().Trim();
//            if (string.IsNullOrWhiteSpace(mot)) return;

//            // Création du dossier Data si absent
//            var dossier = Path.GetDirectoryName(cheminFichier);
//            if (!string.IsNullOrWhiteSpace(dossier) && !Directory.Exists(dossier))
//            {
//                Directory.CreateDirectory(dossier);
//            }

//            List<MotMedical> lexique;

//            // Chargement du fichier JSON existant ou initialisation
//            if (File.Exists(cheminFichier))
//            {
//                var contenu = await File.ReadAllTextAsync(cheminFichier);
//                lexique = JsonSerializer.Deserialize<List<MotMedical>>(contenu) ?? new();
//            }
//            else
//            {
//                lexique = new List<MotMedical>();
//            }

//            // Vérifie si le mot est déjà présent
//            if (lexique.Any(m => m.Mot == mot)) return;

//            // Déduction de la spécialité médicale
//            var specialite = DéduireSpecialite(mot);

//            // Ajout du mot au lexique
//            lexique.Add(new MotMedical
//            {
//                Mot = mot,
//                Specialite = specialite,
//                Poids = 5
//            });

//            // Sauvegarde du fichier JSON
//            var json = JsonSerializer.Serialize(lexique, new JsonSerializerOptions { WriteIndented = true });
//            await File.WriteAllTextAsync(cheminFichier, json);

//            _logger.LogInformation("✅ Mot médical ajouté : {Mot} ({Specialite})", mot, specialite);
//        }
//        /// <summary>
//        /// Déduit la spécialité médicale d’un mot en fonction de ses racines.
//        /// </summary>
//        private string DéduireSpecialite(string mot)
//        {
//            mot = mot.ToLowerInvariant();

//            if (mot.Contains("cardio")) return "Cardiologie";
//            if (mot.Contains("neuro")) return "Neurologie";
//            if (mot.Contains("psy")) return "Psychiatrie";
//            if (mot.Contains("dermat")) return "Dermatologie";
//            if (mot.Contains("gastro")) return "Gastro-entérologie";
//            if (mot.Contains("hépat")) return "Hépatologie";
//            if (mot.Contains("pneumo") || mot.Contains("pulmo")) return "Pneumologie";
//            if (mot.Contains("néphro") || mot.Contains("renal")) return "Néphrologie";
//            if (mot.Contains("uro")) return "Urologie";
//            if (mot.Contains("gyneco") || mot.Contains("obstet")) return "Gynécologie-Obstétrique";
//            if (mot.Contains("androlog")) return "Andrologie";
//            if (mot.Contains("ophtalmo")) return "Ophtalmologie";
//            if (mot.Contains("orl") || mot.Contains("oto") || mot.Contains("rhino") || mot.Contains("laryngo")) return "ORL";
//            if (mot.Contains("rhumat")) return "Rhumatologie";
//            if (mot.Contains("orthop")) return "Orthopédie";
//            if (mot.Contains("chir") || mot.Contains("opérat")) return "Chirurgie générale";
//            if (mot.Contains("vascul") || mot.Contains("angi")) return "Chirurgie vasculaire";
//            if (mot.Contains("thorac")) return "Chirurgie thoracique";
//            if (mot.Contains("digest")) return "Chirurgie digestive";
//            if (mot.Contains("neurochir")) return "Neurochirurgie";
//            if (mot.Contains("oncolog")) return "Oncologie";
//            if (mot.Contains("hémato")) return "Hématologie";
//            if (mot.Contains("endocrino")) return "Endocrinologie";
//            if (mot.Contains("diabèt") || mot.Contains("glyc")) return "Diabétologie";
//            if (mot.Contains("infectio") || mot.Contains("septic")) return "Infectiologie";
//            if (mot.Contains("pédiatr")) return "Pédiatrie";
//            if (mot.Contains("gériatr")) return "Gériatrie";
//            if (mot.Contains("allerg")) return "Allergologie";
//            if (mot.Contains("immun")) return "Immunologie";
//            if (mot.Contains("anesth")) return "Anesthésie-Réanimation";
//            if (mot.Contains("réanim")) return "Réanimation";
//            if (mot.Contains("radiolog") || mot.Contains("scanner") || mot.Contains("irm")) return "Radiologie";
//            if (mot.Contains("anatomopath")) return "Anatomopathologie";
//            if (mot.Contains("biolog")) return "Biologie médicale";
//            if (mot.Contains("médecine généra") || mot.Contains("généraliste")) return "Médecine générale";
//            if (mot.Contains("travail")) return "Médecine du travail";
//            if (mot.Contains("sport")) return "Médecine du sport";
//            if (mot.Contains("esthét")) return "Médecine esthétique";
//            if (mot.Contains("dentaire") || mot.Contains("dent") || mot.Contains("odonto")) return "Odontologie";
//            if (mot.Contains("pharmaco")) return "Pharmacologie";
//            if (mot.Contains("toxico")) return "Toxicologie";
//            if (mot.Contains("sexolog")) return "Sexologie";
//            if (mot.Contains("addict")) return "Addictologie";
//            if (mot.Contains("nutrition") || mot.Contains("diétét")) return "Nutrition-Diététique";
//            if (mot.Contains("néonat")) return "Néonatologie";
//            if (mot.Contains("urgenc")) return "Médecine d'urgence";
//            if (mot.Contains("médecine interne")) return "Médecine interne";
//            if (mot.Contains("médecine physique") || mot.Contains("rééducation")) return "MPR (Médecine Physique et Réadaptation)";
//            if (mot.Contains("genet")) return "Génétique médicale";
//            if (mot.Contains("palliati")) return "Soins palliatifs";
//            if (mot.Contains("patholog")) return "Pathologie";
//            if (mot.Contains("virolog")) return "Virologie";
//            if (mot.Contains("parasit")) return "Parasitologie";
//            if (mot.Contains("mycolog")) return "Mycologie";
//            if (mot.Contains("ophtalm")) return "Ophtalmologie";
//            if (mot.Contains("chir maxillo") || mot.Contains("stomato")) return "Chirurgie maxillo-faciale";
//            if (mot.Contains("chir plastique") || mot.Contains("reconstruct")) return "Chirurgie plastique";
//            if (mot.Contains("chir cardio")) return "Chirurgie cardiaque";
//            if (mot.Contains("chir pédiat")) return "Chirurgie pédiatrique";
//            if (mot.Contains("chir vasculaire")) return "Chirurgie vasculaire";
//            if (mot.Contains("chir thorac")) return "Chirurgie thoracique";
//            if (mot.Contains("chir digestive")) return "Chirurgie digestive";
//            if (mot.Contains("chir orthop")) return "Chirurgie orthopédique";
//            if (mot.Contains("chir neuro")) return "Neurochirurgie";
//            if (mot.Contains("chir esthét")) return "Chirurgie esthétique";

//            return "Général";
//        }

//        /// <summary>
//        /// Stub de vectorisation du texte, à remplacer par un moteur IA réel.
//        /// </summary>
//        private async Task<List<float>> VectoriserAsync(string texte)
//        {
//            await Task.Delay(10); // Simulation d’un appel IA
//            return Enumerable.Repeat(0.1f, 128).ToList(); // Vecteur simulé de 128 dimensions
//        }

//    }
//}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.AI.Models;
using SmartMed.Application.Configuration.Database;
using SmartMed.Domain.Entities;

namespace SmartMed.Application.AI.Orchestration
{
    /// <summary>
    /// Orchestrateur IA principal pour retrouver une réponse médicale pertinente à partir d’un prompt utilisateur.
    /// Combine recherche exacte, vectorielle et Deep Learning avancé.
    /// </summary>
    public class IAResponseRetriever
    {
        private readonly IDbContextFactory<SmartMedIA_IntelligenceContext> _dbFactory;
        private readonly ILogger<IAResponseRetriever> _logger;

        public IAResponseRetriever(IDbContextFactory<SmartMedIA_IntelligenceContext> dbFactory, ILogger<IAResponseRetriever> logger)
        {
            _dbFactory = dbFactory;
            _logger = logger;
        }

        /// <summary>
        /// Méthode principale : tente une recherche exacte, puis fallback IA vectoriel, DL, DeepNeural.
        /// </summary>
        public async Task<IAMedicalCaseDetails?> ChercherReponseAvecDetailsAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("⚠️ Prompt vide ou invalide.");
                return null;
            }

            _logger.LogInformation("🔍 Recherche IA pour le prompt : {Prompt}", prompt);

            // 🔹 Étape 1 : recherche exacte
            var exact = await ChercherExacteAsync(prompt);
            if (exact != null && EstPertinent(exact, prompt))
            {
                _logger.LogInformation("✅ Réponse exacte retenue.");
                return exact;
            }

            // 🔹 Étape 2 : Deep Learning
            var dl = await ChercherReponseParApprentissageProfondAsync(prompt);
            if (dl != null && EstPertinent(dl, prompt))
            {
                _logger.LogInformation("✅ Réponse DL retenue.");
                return dl;
            }

            // 🔹 Étape 3 : Vectoriel
            var vectoriel = await ChercherReponseParMatchingVectorielAsync(prompt);
            if (vectoriel != null && EstPertinent(vectoriel, prompt))
            {
                _logger.LogInformation("✅ Réponse vectorielle retenue.");
                return vectoriel;
            }

            // 🔹 Étape 4 : Deep Neural Matching
            var deep = await ChercherReponseDeepNeuralMatchingAsync(prompt);
            if (deep != null && EstPertinent(deep, prompt))
            {
                _logger.LogInformation("✅ Réponse DeepNeural retenue.");
                return deep;
            }

            _logger.LogWarning("❌ Aucun résultat pertinent ou utile trouvé pour le prompt : {Prompt}", prompt);
            return null;
        }


        /// <summary>
        /// Recherche exacte en base sur les symptômes.
        /// </summary>
        private async Task<IAMedicalCaseDetails?> ChercherExacteAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                _logger.LogWarning("⚠️ Prompt vide ou invalide.");
                return null;
            }

            await using var db = _dbFactory.CreateDbContext();

            // 🔁 Récupération des cas valides en base
            var casPotentiels = await db.IA_MedicalCases
                .Where(c =>
                    c.Valide &&
                    !string.IsNullOrWhiteSpace(c.Symptomes) &&
                    !string.IsNullOrWhiteSpace(c.Diagnostic))
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            // 🔍 Comparaison exacte en mémoire (insensible à la casse)
            var cas = casPotentiels
                .FirstOrDefault(c => string.Equals(c.Symptomes.Trim(), prompt.Trim(), StringComparison.OrdinalIgnoreCase));

            if (cas == null)
            {
                _logger.LogInformation("🔁 Aucun cas exact trouvé.");
                return null;
            }

            var score = CalculerScore(cas.Diagnostic, cas.Recommandation);
            var confiance = Math.Clamp(score / 100f, 0f, 1f);

            if (confiance < 0.7f)
            {
                _logger.LogInformation("⛔ Cas exact rejeté : confiance insuffisante. ID={Id}, Score={Score}, Confiance={Conf:F2}", cas.Id, score, confiance);
                return null;
            }

            _logger.LogInformation("📌 Cas exact retenu : ID={Id}, Score={Score}, Confiance={Conf:F2}", cas.Id, score, confiance);

            return new IAMedicalCaseDetails
            {
                Diagnostic = cas.Diagnostic,
                Recommandation = cas.Recommandation ?? "Recommandation exacte",
                Similarite = 1.0f,
                Confiance = confiance,
                Source = "Exact",
                Score = score,
                Timestamp = cas.Timestamp,
                EmbeddingVector = cas.EmbeddingVector ?? new(),
                MotsMedicaux = ExtraireMotsMedicaux(cas.Diagnostic ?? ""),
                Specialite = DéduireSpecialite(cas.Diagnostic ?? "")
            };
        }
        private bool EstPertinent(IAMedicalCaseDetails cas, string prompt)
        {
            if (string.IsNullOrWhiteSpace(cas.Diagnostic)) return false;

            var motsPrompt = ExtraireMotsMedicaux(prompt);
            var motsCas = cas.MotsMedicaux;

            if (motsPrompt.Count == 0 || motsCas.Count == 0) return false;

            var recouvrement = motsPrompt.Intersect(motsCas, StringComparer.OrdinalIgnoreCase).Count();
            var tauxRecouvrement = (float)recouvrement / motsPrompt.Count;

            if (tauxRecouvrement < 0.3f)
            {
                _logger.LogInformation("⛔ Cas rejeté : recouvrement lexical insuffisant ({Taux:F2})", tauxRecouvrement);
                return false;
            }

            if (cas.Score < 30 || cas.Confiance < 0.6f)
            {
                _logger.LogInformation("⛔ Cas rejeté : score ou confiance trop faible.");
                return false;
            }

            return true;
        }


        /// <summary>
        /// Recherche par Deep Learning simulé avec vecteurs d'embedding.
        /// </summary>
        public async Task<IAMedicalCaseDetails?> ChercherReponseParApprentissageProfondAsync(string prompt)
        {
            await using var db = _dbFactory.CreateDbContext();

            // 🔹 Étape 1 : vectorisation du prompt
            var promptEmbedding = await VectoriserAsync(prompt);
            if (promptEmbedding == null || !promptEmbedding.Any(v => v != 0))
            {
                _logger.LogWarning("⚠️ Échec de vectorisation ou vecteur vide.");
                return null;
            }

            // 🔹 Étape 2 : récupération des cas vectorisés valides
            var casVectorisés = await db.IA_MedicalCases
                .Where(c =>
                    c.Valide &&
                    !string.IsNullOrWhiteSpace(c.Diagnostic) &&
                    c.EmbeddingVector != null &&
                    c.EmbeddingVector.Count == promptEmbedding.Count &&
                    c.EmbeddingVector.Any(v => v != 0))
                .ToListAsync();

            if (!casVectorisés.Any())
            {
                _logger.LogInformation("🔎 Aucun cas vectorisé valide trouvé.");
                return null;
            }

            // 🔹 Étape 3 : calcul de similarité et score métier
            var scores = casVectorisés.Select(c =>
            {
                var sim = CosineSimilarity(promptEmbedding, c.EmbeddingVector);
                var score = CalculerScore(c.Diagnostic, c.Recommandation);
                var confiance = (sim * 0.7f + score / 100f * 0.3f);

                _logger.LogInformation("📌 DL Match: ID={Id}, Similarité={Sim:F2}, Score={Score}, Confiance={Conf:F2}",
                    c.Id, sim, score, confiance);

                return new
                {
                    Cas = c,
                    Similarite = sim,
                    Score = score,
                    Confiance = confiance
                };
            })
            .Where(x => x.Similarite >= 0.6f && x.Confiance >= 0.65f) // ✅ Seuils de sécurité
            .OrderByDescending(x => x.Confiance)
            .ToList();

            var meilleur = scores.FirstOrDefault();
            if (meilleur == null)
            {
                _logger.LogInformation("⛔ Aucun cas DL retenu après filtrage.");
                return null;
            }

            // 🔹 Étape 4 : construction du modèle enrichi
            return new IAMedicalCaseDetails
            {
                Diagnostic = meilleur.Cas.Diagnostic,
                Recommandation = meilleur.Cas.Recommandation ?? "Recommandation IA (DL)",
                Similarite = meilleur.Similarite,
                Score = meilleur.Score,
                Confiance = meilleur.Confiance,
                Source = "DL",
                Timestamp = meilleur.Cas.Timestamp,
                EmbeddingVector = meilleur.Cas.EmbeddingVector ?? new(),
                MotsMedicaux = ExtraireMotsMedicaux(meilleur.Cas.Diagnostic ?? ""),
                Specialite = DéduireSpecialite(meilleur.Cas.Diagnostic ?? "")
            };
        }


        /// <summary>
        /// Recherche par matching lexical vectoriel (mots-clés).
        /// </summary>
        public async Task<IAMedicalCaseDetails?> ChercherReponseParMatchingVectorielAsync(string prompt)
        {
            await using var db = _dbFactory.CreateDbContext();

            var motsCles = prompt.ToLower()
                .Split(new[] { ' ', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(m => m.Length > 3)
                .Distinct()
                .ToList();

            var casSimilaires = await db.IA_MedicalCases
                .Where(c =>
                    c.Valide &&
                    !string.IsNullOrWhiteSpace(c.Diagnostic) &&
                    c.EmbeddingVector != null &&
                    c.EmbeddingVector.Any(v => v != 0) &&
                    motsCles.Count(m => c.Symptomes.ToLower().Contains(m)) >= 2)
                .ToListAsync();

            if (!casSimilaires.Any())
            {
                _logger.LogInformation("🔁 Aucun cas vectoriel trouvé.");
                return null;
            }

            var casAvecScores = casSimilaires.Select(c =>
            {
                var score = CalculerScore(c.Diagnostic, c.Recommandation);
                var motsCommuns = motsCles.Count(m => c.Symptomes.ToLower().Contains(m));
                var similarite = Math.Clamp((float)motsCommuns / motsCles.Count, 0f, 1f);
                var confiance = (similarite * 0.6f + score / 100f * 0.4f);

                _logger.LogInformation("📌 Vectoriel Match: ID={Id}, MotsCommuns={Mc}, Similarité={Sim:F2}, Score={Score}, Confiance={Conf:F2}",
                    c.Id, motsCommuns, similarite, score, confiance);

                return new IAMedicalCaseDetails
                {
                    Diagnostic = c.Diagnostic,
                    Recommandation = c.Recommandation ?? "Recommandation IA (vectoriel)",
                    Similarite = similarite,
                    Score = score,
                    Confiance = confiance,
                    Source = "Vectoriel",
                    Timestamp = c.Timestamp,
                    EmbeddingVector = c.EmbeddingVector ?? new(),
                    MotsMedicaux = ExtraireMotsMedicaux(c.Diagnostic ?? ""),
                    Specialite = DéduireSpecialite(c.Diagnostic ?? "")
                };
            })
            .Where(x => x.Confiance >= 0.6f) 
            .OrderByDescending(x => x.Confiance)
            .ToList();

            return casAvecScores.FirstOrDefault();
        }

        /// <summary>
        /// Recherche par encodage neuronal simulé avec attention et cohérence.
        /// </summary>
        public async Task<IAMedicalCaseDetails?> ChercherReponseDeepNeuralMatchingAsync(string prompt)
        {
            await using var db = _dbFactory.CreateDbContext();

            string texteNormalisé = NormaliserTexte(prompt);
            if (string.IsNullOrWhiteSpace(texteNormalisé))
            {
                _logger.LogWarning("⚠️ Prompt vide après normalisation.");
                return null;
            }

            var promptVector = await SimulerEncodageProfondAsync(texteNormalisé);
            if (promptVector == null || !promptVector.Any(v => v != 0))
            {
                _logger.LogWarning("⚠️ Échec d'encodage profond ou vecteur vide.");
                return null;
            }

            var casValides = await db.IA_MedicalCases
                .Where(c =>
                    c.Valide &&
                    !string.IsNullOrWhiteSpace(c.Diagnostic) &&
                    !string.IsNullOrWhiteSpace(c.Symptomes))
                .ToListAsync();

            if (!casValides.Any())
            {
                _logger.LogWarning("⚠️ Aucun cas médical valide disponible pour l’analyse neuronale.");
                return null;
            }

            var analyses = await Task.WhenAll(casValides.Select(async c =>
            {
                var symptomesVec = await SimulerEncodageProfondAsync(NormaliserTexte(c.Symptomes ?? ""));
                var diagnosticVec = await SimulerEncodageProfondAsync(NormaliserTexte(c.Diagnostic ?? ""));
                var recoVec = await SimulerEncodageProfondAsync(NormaliserTexte(c.Recommandation ?? ""));

                if (symptomesVec == null || diagnosticVec == null || recoVec == null ||
                    !symptomesVec.Any(v => v != 0) || !diagnosticVec.Any(v => v != 0))
                {
                    _logger.LogInformation("⛔ Cas ignoré : vecteurs plats ou encodage invalide. ID={Id}", c.Id);
                    return null;
                }

                float simSymptomes = CosineSimilarity(promptVector, symptomesVec);
                float simDiagnostic = CosineSimilarity(promptVector, diagnosticVec);
                float simReco = CosineSimilarity(promptVector, recoVec);

                float attentionScore = (simSymptomes * 0.5f) + (simDiagnostic * 0.35f) + (simReco * 0.15f);
                int nbMotsMedicaux = ExtraireMotsMedicaux(c.Diagnostic ?? "").Count;
                float coherenceScore = 1.0f / (1 + MathF.Exp(-nbMotsMedicaux / 5f));
                float scoreGlobal = (attentionScore * 0.8f) + (coherenceScore * 0.2f);

                _logger.LogInformation("📌 DeepNeural Match: ID={Id}, Attention={Att:F2}, Cohérence={Coh:F2}, ScoreGlobal={Score:F2}",
                    c.Id, attentionScore, coherenceScore, scoreGlobal);

                if (scoreGlobal < 0.65f)
                {
                    _logger.LogInformation("⛔ Cas rejeté : score global insuffisant. ID={Id}", c.Id);
                    return null;
                }

                return new IAMedicalCaseDetails
                {
                    Diagnostic = c.Diagnostic,
                    Recommandation = c.Recommandation ?? "Recommandation IA (DeepNeural)",
                    Similarite = scoreGlobal,
                    Score = CalculerScore(c.Diagnostic, c.Recommandation),
                    Confiance = scoreGlobal,
                    Source = "DeepNeural",
                    Timestamp = c.Timestamp,
                    EmbeddingVector = diagnosticVec,
                    MotsMedicaux = ExtraireMotsMedicaux(c.Diagnostic ?? ""),
                    Specialite = DéduireSpecialite(c.Diagnostic ?? "")
                };
            }));

            var meilleur = analyses.Where(x => x != null).OrderByDescending(x => x.Confiance).FirstOrDefault();
            if (meilleur == null)
            {
                _logger.LogInformation("❌ Aucun cas DeepNeural retenu après filtrage.");
                return null;
            }

            return meilleur;
        }

        /// <summary>
        /// Calcul du score métier basé sur la richesse du diagnostic et la qualité de la recommandation.
        /// </summary>
        private int CalculerScore(string? diagnostic, string? recommandation)
        {
            if (string.IsNullOrWhiteSpace(diagnostic)) return 0;

            var motsMedicaux = ExtraireMotsMedicaux(diagnostic);
            var bonusMedicaux = motsMedicaux.Count * 5;
            var bonusReco = string.IsNullOrWhiteSpace(recommandation) ? 0 : recommandation.Length > 50 ? 10 : 5;

            return Math.Min(100, (diagnostic.Length / 10) + bonusMedicaux + bonusReco);
        }

        /// <summary>
        /// Extraction des mots médicaux à partir du texte, selon lexique, préfixes et suffixes.
        /// </summary>
        private List<string> ExtraireMotsMedicaux(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte)) return new();

            var mots = texte
                .Split(new[] { ' ', '.', ',', ';', ':', '!', '?', '(', ')', '[', ']', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(m => m.ToLowerInvariant().Trim())
                .Distinct();

            var lexique = new[] {
                "infection", "fièvre", "douleur", "traitement", "urgence", "repos", "symptômes",
                "rhume", "grippe", "pneumonie", "toux", "virus", "bactéries", "inflammation"
            };

            var suffixes = new[] { "ite", "ose", "algie", "émie", "ome", "pathie", "rrhée", "ectomie", "scopie", "graphie", "tomie" };
            var prefixes = new[] { "cardio", "neuro", "dermat", "gastro", "hépat", "rénal", "onco", "gyneco", "pneumo", "psych", "immun", "pulmo" };

            return mots.Where(m =>
                lexique.Contains(m) ||
                suffixes.Any(s => m.EndsWith(s)) ||
                prefixes.Any(p => m.StartsWith(p))
            ).ToList();
        }

        /// <summary>
        /// Nettoyage et normalisation du texte pour encodage IA.
        /// </summary>
        private string NormaliserTexte(string texte)
        {
            texte = texte.ToLowerInvariant();
            texte = new string(texte.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
            texte = string.Join(" ", texte.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            return texte.Trim();
        }

        /// <summary>
        /// Vectorisation simulée du texte (128 dimensions).
        /// </summary>
        private async Task<List<float>> VectoriserAsync(string texte)
        {
            await Task.Delay(2); // Simule un encodage rapide
            var rnd = new Random(texte.GetHashCode());
            return Enumerable.Range(0, 128).Select(i => (float)rnd.NextDouble()).ToList();
        }

        /// <summary>
        /// Encodage profond simulé du texte (256 dimensions, tanh).
        /// </summary>
        private async Task<List<float>> SimulerEncodageProfondAsync(string texte)
        {
            await Task.Delay(5); // Simule un encodage neuronal
            var random = new Random(texte.GetHashCode());
            int dimension = 256;
            return Enumerable.Range(0, dimension)
                .Select(i => (float)Math.Tanh(random.NextDouble() * 2 - 1))
                .ToList();
        }

        /// <summary>
        /// Calcul de similarité cosinus entre deux vecteurs.
        /// </summary>
        private float CosineSimilarity(List<float> v1, List<float> v2)
        {
            if (v1.Count != v2.Count) return 0;
            float dot = 0, norm1 = 0, norm2 = 0;
            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                norm1 += v1[i] * v1[i];
                norm2 += v2[i] * v2[i];
            }
            return dot / (MathF.Sqrt(norm1) * MathF.Sqrt(norm2));
        }

        /// <summary>
        /// Déduit la spécialité médicale d’un mot en fonction de ses racines.
        /// </summary>
        private string DéduireSpecialite(string mot)
        {
            mot = mot.ToLowerInvariant();

            if (mot.Contains("cardio")) return "Cardiologie";
            if (mot.Contains("neuro")) return "Neurologie";
            if (mot.Contains("psy")) return "Psychiatrie";
            if (mot.Contains("dermat")) return "Dermatologie";
            if (mot.Contains("gastro")) return "Gastro-entérologie";
            if (mot.Contains("hépat")) return "Hépatologie";
            if (mot.Contains("pneumo") || mot.Contains("pulmo")) return "Pneumologie";
            if (mot.Contains("néphro") || mot.Contains("renal")) return "Néphrologie";
            if (mot.Contains("uro")) return "Urologie";
            if (mot.Contains("gyneco") || mot.Contains("obstet")) return "Gynécologie-Obstétrique";
            if (mot.Contains("androlog")) return "Andrologie";
            if (mot.Contains("ophtalmo")) return "Ophtalmologie";
            if (mot.Contains("orl") || mot.Contains("oto") || mot.Contains("rhino") || mot.Contains("laryngo")) return "ORL";
            if (mot.Contains("rhumat")) return "Rhumatologie";
            if (mot.Contains("orthop")) return "Orthopédie";
            if (mot.Contains("chir") || mot.Contains("opérat")) return "Chirurgie générale";
            if (mot.Contains("vascul") || mot.Contains("angi")) return "Chirurgie vasculaire";
            if (mot.Contains("thorac")) return "Chirurgie thoracique";
            if (mot.Contains("digest")) return "Chirurgie digestive";
            if (mot.Contains("neurochir")) return "Neurochirurgie";
            if (mot.Contains("oncolog")) return "Oncologie";
            if (mot.Contains("hémato")) return "Hématologie";
            if (mot.Contains("endocrino")) return "Endocrinologie";
            if (mot.Contains("diabèt") || mot.Contains("glyc")) return "Diabétologie";
            if (mot.Contains("infectio") || mot.Contains("septic")) return "Infectiologie";
            if (mot.Contains("pédiatr")) return "Pédiatrie";
            if (mot.Contains("gériatr")) return "Gériatrie";
            if (mot.Contains("allerg")) return "Allergologie";
            if (mot.Contains("immun")) return "Immunologie";
            if (mot.Contains("anesth")) return "Anesthésie-Réanimation";
            if (mot.Contains("réanim")) return "Réanimation";
            if (mot.Contains("radiolog") || mot.Contains("scanner") || mot.Contains("irm")) return "Radiologie";
            if (mot.Contains("anatomopath")) return "Anatomopathologie";
            if (mot.Contains("biolog")) return "Biologie médicale";
            if (mot.Contains("médecine généra") || mot.Contains("généraliste")) return "Médecine générale";
            if (mot.Contains("travail")) return "Médecine du travail";
            if (mot.Contains("sport")) return "Médecine du sport";
            if (mot.Contains("esthét")) return "Médecine esthétique";
            if (mot.Contains("dentaire") || mot.Contains("dent") || mot.Contains("odonto")) return "Odontologie";
            if (mot.Contains("pharmaco")) return "Pharmacologie";
            if (mot.Contains("toxico")) return "Toxicologie";
            if (mot.Contains("sexolog")) return "Sexologie";
            if (mot.Contains("addict")) return "Addictologie";
            if (mot.Contains("nutrition") || mot.Contains("diétét")) return "Nutrition-Diététique";
            if (mot.Contains("néonat")) return "Néonatologie";
            if (mot.Contains("urgenc")) return "Médecine d'urgence";
            if (mot.Contains("médecine interne")) return "Médecine interne";
            if (mot.Contains("médecine physique") || mot.Contains("rééducation")) return "MPR (Médecine Physique et Réadaptation)";
            if (mot.Contains("genet")) return "Génétique médicale";
            if (mot.Contains("palliati")) return "Soins palliatifs";
            if (mot.Contains("patholog")) return "Pathologie";
            if (mot.Contains("virolog")) return "Virologie";
            if (mot.Contains("parasit")) return "Parasitologie";
            if (mot.Contains("mycolog")) return "Mycologie";
            if (mot.Contains("ophtalm")) return "Ophtalmologie";
            if (mot.Contains("chir maxillo") || mot.Contains("stomato")) return "Chirurgie maxillo-faciale";
            if (mot.Contains("chir plastique") || mot.Contains("reconstruct")) return "Chirurgie plastique";
            if (mot.Contains("chir cardio")) return "Chirurgie cardiaque";
            if (mot.Contains("chir pédiat")) return "Chirurgie pédiatrique";
            if (mot.Contains("chir vasculaire")) return "Chirurgie vasculaire";
            if (mot.Contains("chir thorac")) return "Chirurgie thoracique";
            if (mot.Contains("chir digestive")) return "Chirurgie digestive";
            if (mot.Contains("chir orthop")) return "Chirurgie orthopédique";
            if (mot.Contains("chir neuro")) return "Neurochirurgie";
            if (mot.Contains("chir esthét")) return "Chirurgie esthétique";

            return "Général";
        }

    }
}
