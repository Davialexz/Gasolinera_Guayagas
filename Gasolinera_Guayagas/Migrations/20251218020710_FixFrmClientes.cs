using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gasolinera_Guayagas.Migrations
{
    /// <inheritdoc />
    public partial class FixFrmClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VentaProductos_ProductosAdicionales_ProductoAdicionalId",
                table: "VentaProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_VentaProductos_Ventas_VentaId",
                table: "VentaProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Combustibles_CombustibleId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentaProductos",
                table: "VentaProductos");

            migrationBuilder.RenameTable(
                name: "VentaProductos",
                newName: "VentaProducto");

            migrationBuilder.RenameIndex(
                name: "IX_VentaProductos_VentaId",
                table: "VentaProducto",
                newName: "IX_VentaProducto_VentaId");

            migrationBuilder.RenameIndex(
                name: "IX_VentaProductos_ProductoAdicionalId",
                table: "VentaProducto",
                newName: "IX_VentaProducto_ProductoAdicionalId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "Ventas",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Galones",
                table: "Ventas",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "ProductosAdicionales",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioGalon",
                table: "Combustibles",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ExistenciaGalones",
                table: "Combustibles",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentaProducto",
                table: "VentaProducto",
                column: "VentaProductoId");

            migrationBuilder.AddForeignKey(
                name: "FK_VentaProducto_ProductosAdicionales_ProductoAdicionalId",
                table: "VentaProducto",
                column: "ProductoAdicionalId",
                principalTable: "ProductosAdicionales",
                principalColumn: "ProductoAdicionalId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VentaProducto_Ventas_VentaId",
                table: "VentaProducto",
                column: "VentaId",
                principalTable: "Ventas",
                principalColumn: "VentaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Combustibles_CombustibleId",
                table: "Ventas",
                column: "CombustibleId",
                principalTable: "Combustibles",
                principalColumn: "CombustibleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "EmpleadoId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VentaProducto_ProductosAdicionales_ProductoAdicionalId",
                table: "VentaProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_VentaProducto_Ventas_VentaId",
                table: "VentaProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Combustibles_CombustibleId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentaProducto",
                table: "VentaProducto");

            migrationBuilder.RenameTable(
                name: "VentaProducto",
                newName: "VentaProductos");

            migrationBuilder.RenameIndex(
                name: "IX_VentaProducto_VentaId",
                table: "VentaProductos",
                newName: "IX_VentaProductos_VentaId");

            migrationBuilder.RenameIndex(
                name: "IX_VentaProducto_ProductoAdicionalId",
                table: "VentaProductos",
                newName: "IX_VentaProductos_ProductoAdicionalId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "Ventas",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "Galones",
                table: "Ventas",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "ProductosAdicionales",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioGalon",
                table: "Combustibles",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExistenciaGalones",
                table: "Combustibles",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentaProductos",
                table: "VentaProductos",
                column: "VentaProductoId");

            migrationBuilder.AddForeignKey(
                name: "FK_VentaProductos_ProductosAdicionales_ProductoAdicionalId",
                table: "VentaProductos",
                column: "ProductoAdicionalId",
                principalTable: "ProductosAdicionales",
                principalColumn: "ProductoAdicionalId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VentaProductos_Ventas_VentaId",
                table: "VentaProductos",
                column: "VentaId",
                principalTable: "Ventas",
                principalColumn: "VentaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Combustibles_CombustibleId",
                table: "Ventas",
                column: "CombustibleId",
                principalTable: "Combustibles",
                principalColumn: "CombustibleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "EmpleadoId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
