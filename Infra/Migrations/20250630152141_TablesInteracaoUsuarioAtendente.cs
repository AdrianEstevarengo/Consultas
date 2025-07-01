using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class TablesInteracaoUsuarioAtendente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SessoesChat",
                schema: "AgendaConsulta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AtendenteId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataInicioAtendimento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataEncerramento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotivoSolicitacao = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessoesChat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FilaAtendimento",
                schema: "AgendaConsulta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessaoChatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioNome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotivoSolicitacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataSolicitacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FilaAtendimento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FilaAtendimento_SessoesChat_SessaoChatId",
                        column: x => x.SessaoChatId,
                        principalSchema: "AgendaConsulta",
                        principalTable: "SessoesChat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MensagemChat",
                schema: "AgendaConsulta",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessaoChatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Conteudo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remetente = table.Column<int>(type: "int", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Visualizada = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensagemChat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MensagemChat_SessoesChat_SessaoChatId",
                        column: x => x.SessaoChatId,
                        principalSchema: "AgendaConsulta",
                        principalTable: "SessoesChat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FilaAtendimento_SessaoChatId",
                schema: "AgendaConsulta",
                table: "FilaAtendimento",
                column: "SessaoChatId");

            migrationBuilder.CreateIndex(
                name: "IX_MensagemChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MensagemChat",
                column: "SessaoChatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FilaAtendimento",
                schema: "AgendaConsulta");

            migrationBuilder.DropTable(
                name: "MensagemChat",
                schema: "AgendaConsulta");

            migrationBuilder.DropTable(
                name: "SessoesChat",
                schema: "AgendaConsulta");
        }
    }
}
