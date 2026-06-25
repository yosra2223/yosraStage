using FluentValidation;
using SmartMed.Application.Metier.Note.Queries;

namespace SmartMed.Application.Metier.Note.Validators
{
    public class GetNoteByIdValidator : AbstractValidator<GetNoteByIdQuery>
    {
        public GetNoteByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("L’Id de la note doit être valide.");
        }
    }

    public class GetNotesByUserValidator : AbstractValidator<GetNotesByUserQuery>
    {
        public GetNotesByUserValidator()
        {
            RuleFor(x => x.IdUser).GreaterThan(0).WithMessage("L’Id utilisateur doit être valide.");
        }
    }

    public class GetNotesByPatientValidator : AbstractValidator<GetNotesByPatientQuery>
    {
        public GetNotesByPatientValidator()
        {
            RuleFor(x => x.IdPatient).GreaterThan(0).WithMessage("L’Id patient doit être valide.");
        }
    }

    public class GetNotesByConsultationValidator : AbstractValidator<GetNotesByConsultationQuery>
    {
        public GetNotesByConsultationValidator()
        {
            RuleFor(x => x.IdConsultation).GreaterThan(0).WithMessage("L’Id consultation doit être valide.");
        }
    }

    public class GetNotesByTypeValidator : AbstractValidator<GetNotesByTypeQuery>
    {
        public GetNotesByTypeValidator()
        {
            RuleFor(x => x.IdType).GreaterThan(0).WithMessage("L’Id type doit être valide.");
        }
    }
}
