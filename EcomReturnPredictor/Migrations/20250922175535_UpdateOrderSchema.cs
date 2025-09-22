using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcomReturnPredictor.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOrderSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Product",
                table: "Orders",
                newName: "User_Location");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Orders",
                newName: "User_ID");

            migrationBuilder.RenameColumn(
                name: "PredictedReturn",
                table: "Orders",
                newName: "Days_to_Return");

            migrationBuilder.RenameColumn(
                name: "OrderNumber",
                table: "Orders",
                newName: "User_Gender");

            migrationBuilder.RenameColumn(
                name: "CustomerEmail",
                table: "Orders",
                newName: "Shipping_Method");

            migrationBuilder.AddColumn<decimal>(
                name: "Discount_Applied",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Order_Date",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Order_ID",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Order_Quantity",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Payment_Method",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Product_Category",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Product_ID",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Product_Price",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Return_Date",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Return_Reason",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Return_Status",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "User_Age",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discount_Applied",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Order_Date",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Order_ID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Order_Quantity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Payment_Method",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Product_Category",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Product_ID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Product_Price",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Return_Date",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Return_Reason",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Return_Status",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "User_Age",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "User_Location",
                table: "Orders",
                newName: "Product");

            migrationBuilder.RenameColumn(
                name: "User_ID",
                table: "Orders",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "User_Gender",
                table: "Orders",
                newName: "OrderNumber");

            migrationBuilder.RenameColumn(
                name: "Shipping_Method",
                table: "Orders",
                newName: "CustomerEmail");

            migrationBuilder.RenameColumn(
                name: "Days_to_Return",
                table: "Orders",
                newName: "PredictedReturn");
        }
    }
}
