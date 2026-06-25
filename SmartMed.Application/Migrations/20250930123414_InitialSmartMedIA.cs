using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartMed.Application.Migrations
{
    /// <inheritdoc />
    public partial class InitialSmartMedIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IA_AuditLogs",
                columns: table => new
                {
                    AuditId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryKey = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_AuditLogs", x => x.AuditId);
                });

            migrationBuilder.CreateTable(
                name: "IA_Benchmarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Prompt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Response = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Benchmarks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IA_Corrections",
                columns: table => new
                {
                    CorrectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResponseId = table.Column<int>(type: "int", nullable: false),
                    CorrectedText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorrectionReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorrectedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorrectedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Corrections", x => x.CorrectionId);
                });

            migrationBuilder.CreateTable(
                name: "IA_LearningEvents",
                columns: table => new
                {
                    LearningId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InputData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OutputData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Confidence = table.Column<float>(type: "real", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_LearningEvents", x => x.LearningId);
                });

            migrationBuilder.CreateTable(
                name: "IA_MedicalCases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Symptomes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Diagnostic = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Recommandation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Valide = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_MedicalCases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IA_ModelOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SystemPrompt = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_ModelOptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IA_Models",
                columns: table => new
                {
                    ModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RegisteredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Models", x => x.ModelId);
                });

            migrationBuilder.CreateTable(
                name: "IA_Prompts",
                columns: table => new
                {
                    PromptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    PromptText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PromptType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Prompts", x => x.PromptId);
                });

            migrationBuilder.CreateTable(
                name: "IA_Responses",
                columns: table => new
                {
                    ResponseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PromptId = table.Column<int>(type: "int", nullable: false),
                    ResponseText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokensUsed = table.Column<int>(type: "int", nullable: false),
                    LatencyMs = table.Column<int>(type: "int", nullable: false),
                    Confidence = table.Column<float>(type: "real", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Responses", x => x.ResponseId);
                });

            migrationBuilder.CreateTable(
                name: "IA_Sessions",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserReference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Context = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_Sessions", x => x.SessionId);
                });

            migrationBuilder.CreateTable(
                name: "IA_SimulationCases",
                columns: table => new
                {
                    CaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symptoms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpectedDiagnosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifficultyLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_SimulationCases", x => x.CaseId);
                });

            migrationBuilder.CreateTable(
                name: "IA_SimulationRuns",
                columns: table => new
                {
                    RunId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    PromptText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponseText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<float>(type: "real", nullable: false),
                    Passed = table.Column<bool>(type: "bit", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_SimulationRuns", x => x.RunId);
                });

            migrationBuilder.CreateTable(
                name: "IA_StorageRegistry",
                columns: table => new
                {
                    StorageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    SerializedJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsLegacy = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_StorageRegistry", x => x.StorageId);
                });

            migrationBuilder.CreateTable(
                name: "IA_TokenUsage",
                columns: table => new
                {
                    UsageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResponseId = table.Column<int>(type: "int", nullable: false),
                    PromptTokens = table.Column<int>(type: "int", nullable: false),
                    ResponseTokens = table.Column<int>(type: "int", nullable: false),
                    TotalTokens = table.Column<int>(type: "int", nullable: false, computedColumnSql: "[PromptTokens] + [ResponseTokens]", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IA_TokenUsage", x => x.UsageId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IA_MedicalCases_Nom",
                table: "IA_MedicalCases",
                column: "Nom");

            migrationBuilder.CreateIndex(
                name: "IX_IA_Prompts_ModelId_SessionId",
                table: "IA_Prompts",
                columns: new[] { "ModelId", "SessionId" });

            migrationBuilder.CreateIndex(
                name: "IX_IA_Responses_PromptId",
                table: "IA_Responses",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_IA_SimulationRuns_ModelId_CaseId",
                table: "IA_SimulationRuns",
                columns: new[] { "ModelId", "CaseId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IA_AuditLogs");

            migrationBuilder.DropTable(
                name: "IA_Benchmarks");

            migrationBuilder.DropTable(
                name: "IA_Corrections");

            migrationBuilder.DropTable(
                name: "IA_LearningEvents");

            migrationBuilder.DropTable(
                name: "IA_MedicalCases");

            migrationBuilder.DropTable(
                name: "IA_ModelOptions");

            migrationBuilder.DropTable(
                name: "IA_Models");

            migrationBuilder.DropTable(
                name: "IA_Prompts");

            migrationBuilder.DropTable(
                name: "IA_Responses");

            migrationBuilder.DropTable(
                name: "IA_Sessions");

            migrationBuilder.DropTable(
                name: "IA_SimulationCases");

            migrationBuilder.DropTable(
                name: "IA_SimulationRuns");

            migrationBuilder.DropTable(
                name: "IA_StorageRegistry");

            migrationBuilder.DropTable(
                name: "IA_TokenUsage");
        }
    }
}
