using MediatR;

namespace SmartMed.Application.Authentication.Register
{
    public class RegisterCommand : IRequest<string>
    {
        public int Id_Role { get; set; }
        public string? Prefix { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Adresse { get; set; }
        public string? Phone_Number { get; set; }
        public string? Email { get; set; }
        public DateTime Birth_Date { get; set; }
        public int? Gender { get; set; }
        public string? Password { get; set; }
        public int? Id_Cabinet { get; set; }
    }
}
