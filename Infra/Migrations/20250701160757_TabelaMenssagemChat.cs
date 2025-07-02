using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class TabelaMenssagemChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MensagemChat_SessoesChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MensagemChat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MensagemChat",
                schema: "AgendaConsulta",
                table: "MensagemChat");

            migrationBuilder.RenameTable(
                name: "MensagemChat",
                schema: "AgendaConsulta",
                newName: "MenssagensChat",
                newSchema: "AgendaConsulta");

            migrationBuilder.RenameIndex(
                name: "IX_MensagemChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MenssagensChat",
                newName: "IX_MenssagensChat_SessaoChatId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MenssagensChat",
                schema: "AgendaConsulta",
                table: "MenssagensChat",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MenssagensChat_SessoesChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MenssagensChat",
                column: "SessaoChatId",
                principalSchema: "AgendaConsulta",
                principalTable: "SessoesChat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenssagensChat_SessoesChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MenssagensChat");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MenssagensChat",
                schema: "AgendaConsulta",
                table: "MenssagensChat");

            migrationBuilder.RenameTable(
                name: "MenssagensChat",
                schema: "AgendaConsulta",
                newName: "MensagemChat",
                newSchema: "AgendaConsulta");

            migrationBuilder.RenameIndex(
                name: "IX_MenssagensChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MensagemChat",
                newName: "IX_MensagemChat_SessaoChatId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MensagemChat",
                schema: "AgendaConsulta",
                table: "MensagemChat",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MensagemChat_SessoesChat_SessaoChatId",
                schema: "AgendaConsulta",
                table: "MensagemChat",
                column: "SessaoChatId",
                principalSchema: "AgendaConsulta",
                principalTable: "SessoesChat",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
