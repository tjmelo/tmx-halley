using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Estoque.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QuantidadeEmEstoque0",
                table: "Produtos",
                newName: "QuantidadeEmEstoque");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QuantidadeEmEstoque",
                table: "Produtos",
                newName: "QuantidadeEmEstoque0");
        }
    }
}
