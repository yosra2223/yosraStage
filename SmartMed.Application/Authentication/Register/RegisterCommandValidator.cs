using FluentValidation;
using SmartMed.Application.Authentication.Register;

namespace SmartMed.Application.Authentication.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            //  Email : format + présence
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("L'email est obligatoire.")
                .EmailAddress().WithMessage("Format d'email invalide.");

            //  Mot de passe : complexité + longueur
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Le mot de passe est obligatoire.")
                .MinimumLength(6).WithMessage("Le mot de passe doit contenir au moins 6 caractères.")
                .Matches(@"[A-Z]").WithMessage("Le mot de passe doit contenir une majuscule.")
                .Matches(@"[a-z]").WithMessage("Le mot de passe doit contenir une minuscule.")
                .Matches(@"\d").WithMessage("Le mot de passe doit contenir un chiffre.")
                .Matches(@"[\@\!\?\*\.]").WithMessage("Le mot de passe doit contenir un caractère spécial.");

            //  Prénom, nom, civilité
            RuleFor(x => x.First_Name)
                .NotEmpty().WithMessage("Le prénom est obligatoire.");

            RuleFor(x => x.Last_Name)
                .NotEmpty().WithMessage("Le nom est obligatoire.");

            RuleFor(x => x.Prefix)
                .NotEmpty().WithMessage("La civilité est obligatoire.");

            //  Date de naissance : validité + âge minimum
            RuleFor(x => x.Birth_Date)
                .NotEmpty().WithMessage("La date de naissance est obligatoire.")
                .LessThan(DateTime.Today).WithMessage("La date de naissance doit être dans le passé.")
                .GreaterThan(DateTime.Today.AddYears(-120)).WithMessage("La date de naissance est trop ancienne.")
                .LessThanOrEqualTo(DateTime.Today.AddYears(-20)).WithMessage("L'utilisateur doit avoir au moins 20 ans.");

            //  Rôle : obligatoire
            RuleFor(x => x.Id_Role)
                .GreaterThan(0).WithMessage("Le rôle est obligatoire.");

            //  Cabinet : obligatoire
            RuleFor(x => x.Id_Cabinet)
                .GreaterThan(0).WithMessage("Le cabinet est obligatoire pour tout utilisateur.");
        }
    }
}
