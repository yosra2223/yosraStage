using FluentValidation;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Application.Metier.Patients.DTOs;
using System;

namespace SmartMed.Application.Metier.Patients.Validators
{
    public class GeneralPatientValidator : AbstractValidator<GeneralPatientDto>
    {
        public GeneralPatientValidator(ICabinetService cabinetService)
        {
            // Champs obligatoires
            RuleFor(p => p.Prefix)
                .NotEmpty().WithMessage("Le préfixe est requis.")
                .MaximumLength(20).WithMessage("Le préfixe ne doit pas dépasser 20 caractères.");

            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("Le prénom est requis.")
                .MaximumLength(1000).WithMessage("Le prénom ne doit pas dépasser 1000 caractères.");

            RuleFor(p => p.LastName)
                .NotEmpty().WithMessage("Le nom est requis.")
                .MaximumLength(1000).WithMessage("Le nom ne doit pas dépasser 1000 caractères.");

            RuleFor(p => p.BirthDate)
                .LessThan(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La date de naissance doit être antérieure à aujourd’hui.");

            RuleFor(p => p.Adresse)
                .NotEmpty().WithMessage("L'adresse est requise.")
                .MaximumLength(1000).WithMessage("L'adresse ne doit pas dépasser 1000 caractères.");

            RuleFor(p => p.PhoneNumber)
                .NotEmpty().WithMessage("Le numéro de téléphone est requis.")
                .MaximumLength(50).WithMessage("Le numéro de téléphone ne doit pas dépasser 50 caractères.");

            RuleFor(p => p.CIN)
                 .Length(8).WithMessage("Le CIN doit contenir exactement 8 caractères.")
                 .When(p => !string.IsNullOrWhiteSpace(p.CIN));

            RuleFor(p => p.Email)
                .EmailAddress().WithMessage("L'email n'est pas valide.")
                .MaximumLength(255).WithMessage("L'email ne doit pas dépasser 255 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.Email));


            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("Le mot de passe est requis.")
                .MaximumLength(255).WithMessage("Le mot de passe ne doit pas dépasser 255 caractères.");

            RuleFor(p => p.Gender)
                .NotNull().WithMessage("Le genre est requis.")
                .InclusiveBetween(0, 2).WithMessage("Le genre doit être 0 (Homme), 1 (Femme), ou 2 (Autre).");

            RuleFor(p => p.CNSS)
             .MaximumLength(1000).WithMessage("Le CNSS ne doit pas dépasser 1000 caractères.")
             .When(p => !string.IsNullOrWhiteSpace(p.CNSS));


            RuleFor(p => p.HasAssurance)
                .NotNull().WithMessage("Le champ 'Assurance' est requis.");

            RuleFor(p => p.StateCivil)
                .InclusiveBetween(0, 5).WithMessage("L'état civil doit être entre 0 et 5.");

            RuleFor(p => p.Enabled)
                .NotNull().WithMessage("Le champ 'Activé' est requis.");

          

            // Champs facultatifs : validés uniquement si renseignés
            RuleFor(p => p.Blood)
                .InclusiveBetween(0, 8)
                .WithMessage("Le groupe sanguin doit être entre 0 et 8.")
                .When(p => p.Blood.HasValue);

            RuleFor(p => p.ConjointFirstName)
                .MaximumLength(1000).WithMessage("Le prénom du conjoint ne doit pas dépasser 1000 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.ConjointFirstName));

            RuleFor(p => p.ConjointLastName)
                .MaximumLength(1000).WithMessage("Le nom du conjoint ne doit pas dépasser 1000 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.ConjointLastName));

            RuleFor(p => p.ConjointBirthDate)
                .LessThan(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La date de naissance du conjoint doit être antérieure à aujourd’hui.")
                .When(p => p.ConjointBirthDate.HasValue);

            RuleFor(p => p.ConjointPhoneNumber)
                .MaximumLength(50).WithMessage("Le téléphone du conjoint ne doit pas dépasser 50 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.ConjointPhoneNumber));

            RuleFor(p => p.ConjointCIN)
                .Length(8).WithMessage("Le CIN du conjoint doit contenir exactement 8 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.ConjointCIN));

            RuleFor(p => p.ConjointEmail)
                .EmailAddress().WithMessage("L'email du conjoint n'est pas valide.")
                .MaximumLength(255).WithMessage("L'email du conjoint ne doit pas dépasser 255 caractères.")
                .When(p => !string.IsNullOrWhiteSpace(p.ConjointEmail));

            RuleFor(p => p.ConjointBlood)
                .InclusiveBetween(0, 8)
                .WithMessage("Le groupe sanguin du conjoint doit être entre 0 et 8.")
                .When(p => p.ConjointBlood.HasValue);
        }
    }
}
