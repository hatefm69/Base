using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Data.Migrations
{
    public partial class init4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_AspNetUsers_User_Id",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductBases_ProductUnits_Unit_Id",
                table: "ProductBases");

            migrationBuilder.DropTable(
                name: "CommisionTransactions");

            migrationBuilder.DropTable(
                name: "DeclareLocationCars");

            migrationBuilder.DropTable(
                name: "Drivers");

            migrationBuilder.DropTable(
                name: "Features");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "ProductBundles");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ProductUnits");

            migrationBuilder.DropTable(
                name: "QRCodes");

            migrationBuilder.DropTable(
                name: "RoleSales");

            migrationBuilder.DropTable(
                name: "TraceLocations");

            migrationBuilder.DropTable(
                name: "FeatureTypes");

            migrationBuilder.DropTable(
                name: "FileTypes");

            migrationBuilder.DropTable(
                name: "CommisionTypes");

            migrationBuilder.DropTable(
                name: "StateProducts");

            migrationBuilder.DropTable(
                name: "PreInvoices");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "StateSales");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_User_Id",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Product_Code",
                table: "ProductBases");

            migrationBuilder.DropColumn(
                name: "User_Id",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Branch_Code",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "Branch_Name",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "AccountBank_ID",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "Product_Name",
                table: "ProductBases",
                newName: "Code");

            migrationBuilder.AddColumn<string>(
                name: "Value",
                table: "ProductBases",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "ContactTypes",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Contacts",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<int>(
                name: "Branch_Id",
                table: "Contacts",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Branches",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Branches",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "OperatorTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(maxLength: 100, nullable: false),
                    TypeValue = table.Column<int>(nullable: false),
                    OperatorMoneyValue = table.Column<int>(nullable: false),
                    Priority = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperatorTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaleRoleTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleRoleTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransActions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Credit = table.Column<decimal>(nullable: false),
                    Debit = table.Column<decimal>(nullable: false),
                    Date_Dm = table.Column<DateTime>(nullable: false),
                    Date_Ds = table.Column<string>(maxLength: 10, nullable: false),
                    Description = table.Column<string>(maxLength: 200, nullable: false),
                    User_Id = table.Column<int>(nullable: false),
                    InvoiceD_Id = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransActions_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceHS",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Salcust_Si = table.Column<int>(nullable: false),
                    Salinvch_Cu = table.Column<int>(maxLength: 50, nullable: false),
                    Salcust_Cu = table.Column<string>(maxLength: 100, nullable: false),
                    Salcust_Tp = table.Column<string>(maxLength: 100, nullable: false),
                    Date_Dm = table.Column<DateTime>(nullable: false),
                    Date_Ds = table.Column<string>(maxLength: 10, nullable: false),
                    State_Id = table.Column<int>(nullable: false),
                    Branch_Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceHS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceHS_Branches_Branch_Id",
                        column: x => x.Branch_Id,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceHS_States_State_Id",
                        column: x => x.State_Id,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceDS",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    InvoiceH_Id = table.Column<int>(nullable: false),
                    Money = table.Column<decimal>(nullable: false),
                    Qty = table.Column<decimal>(nullable: false),
                    ProductBase_Id = table.Column<int>(nullable: false),
                    TransAction_Id = table.Column<int>(nullable: false),
                    State_Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceDS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceDS_InvoiceHS_InvoiceH_Id",
                        column: x => x.InvoiceH_Id,
                        principalTable: "InvoiceHS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceDS_ProductBases_ProductBase_Id",
                        column: x => x.ProductBase_Id,
                        principalTable: "ProductBases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceDS_States_State_Id",
                        column: x => x.State_Id,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceDS_TransActions_TransAction_Id",
                        column: x => x.TransAction_Id,
                        principalTable: "TransActions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaleRoles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SaleRoleType_Id = table.Column<int>(nullable: false),
                    User_Id = table.Column<int>(nullable: false),
                    InvoiceH_Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleRoles_InvoiceHS_InvoiceH_Id",
                        column: x => x.InvoiceH_Id,
                        principalTable: "InvoiceHS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleRoles_SaleRoleTypes_SaleRoleType_Id",
                        column: x => x.SaleRoleType_Id,
                        principalTable: "SaleRoleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleRoles_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Operators",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OperatorType_Id = table.Column<int>(nullable: false),
                    InvoiceD_Id = table.Column<int>(nullable: false),
                    Price = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Operators_InvoiceDS_InvoiceD_Id",
                        column: x => x.InvoiceD_Id,
                        principalTable: "InvoiceDS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Operators_OperatorTypes_OperatorType_Id",
                        column: x => x.OperatorType_Id,
                        principalTable: "OperatorTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_InvoiceH_Id",
                table: "InvoiceDS",
                column: "InvoiceH_Id");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_ProductBase_Id",
                table: "InvoiceDS",
                column: "ProductBase_Id");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_State_Id",
                table: "InvoiceDS",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDS_TransAction_Id",
                table: "InvoiceDS",
                column: "TransAction_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceHS_Branch_Id",
                table: "InvoiceHS",
                column: "Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceHS_State_Id",
                table: "InvoiceHS",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Operators_InvoiceD_Id",
                table: "Operators",
                column: "InvoiceD_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Operators_OperatorType_Id",
                table: "Operators",
                column: "OperatorType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_SaleRoles_InvoiceH_Id",
                table: "SaleRoles",
                column: "InvoiceH_Id");

            migrationBuilder.CreateIndex(
                name: "IX_SaleRoles_SaleRoleType_Id",
                table: "SaleRoles",
                column: "SaleRoleType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_SaleRoles_User_Id",
                table: "SaleRoles",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TransActions_User_Id",
                table: "TransActions",
                column: "User_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBases_Units_Unit_Id",
                table: "ProductBases",
                column: "Unit_Id",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductBases_Units_Unit_Id",
                table: "ProductBases");

            migrationBuilder.DropTable(
                name: "Operators");

            migrationBuilder.DropTable(
                name: "SaleRoles");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "InvoiceDS");

            migrationBuilder.DropTable(
                name: "OperatorTypes");

            migrationBuilder.DropTable(
                name: "SaleRoleTypes");

            migrationBuilder.DropTable(
                name: "InvoiceHS");

            migrationBuilder.DropTable(
                name: "TransActions");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "ProductBases");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Branches");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "ProductBases",
                newName: "Product_Name");

            migrationBuilder.AddColumn<string>(
                name: "Product_Code",
                table: "ProductBases",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "ContactTypes",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Contacts",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "Branch_Id",
                table: "Contacts",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<int>(
                name: "User_Id",
                table: "Contacts",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Branch_Code",
                table: "Branches",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Branch_Name",
                table: "Branches",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AccountBank_ID",
                table: "AspNetUsers",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: false),
                    User_Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommisionTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommisionTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeatureTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: false),
                    ValueType = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Extension = table.Column<string>(nullable: true),
                    MIME_Type = table.Column<string>(nullable: false),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductBundles",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Active = table.Column<bool>(nullable: false),
                    EndDate_Dm = table.Column<DateTime>(nullable: false),
                    EndDate_Ds = table.Column<string>(nullable: false),
                    PackName = table.Column<string>(nullable: false),
                    ProductId = table.Column<int>(nullable: true),
                    Product_Id = table.Column<int>(nullable: false),
                    Qty = table.Column<int>(nullable: false),
                    StartDate_Dm = table.Column<DateTime>(nullable: false),
                    StartDate_Ds = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBundles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductBundles_ProductBases_ProductId",
                        column: x => x.ProductId,
                        principalTable: "ProductBases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductUnits",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QRCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false, defaultValueSql: "NEWSEQUENTIALID()"),
                    Customer_Code = table.Column<string>(nullable: false),
                    Customer_Phone = table.Column<string>(nullable: false),
                    Date_Dm = table.Column<DateTime>(nullable: false),
                    Invoice_Code = table.Column<string>(nullable: false),
                    User_Id = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QRCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StateProducts",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateProducts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StateSales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateSales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeclareLocationCars",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Car_Id = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    Location = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeclareLocationCars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeclareLocationCars_Cars_Car_Id",
                        column: x => x.Car_Id,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Drivers",
                columns: table => new
                {
                    Car_Id = table.Column<int>(nullable: false),
                    User_Id = table.Column<int>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drivers", x => new { x.Car_Id, x.User_Id });
                    table.ForeignKey(
                        name: "FK_Drivers_Cars_Car_Id",
                        column: x => x.Car_Id,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Drivers_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TraceLocations",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Car_Id = table.Column<int>(nullable: false),
                    Location = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraceLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TraceLocations_Cars_Car_Id",
                        column: x => x.Car_Id,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommisionTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CommisionType_Id = table.Column<int>(nullable: false),
                    Credit = table.Column<decimal>(nullable: false),
                    DateDm = table.Column<DateTime>(nullable: false),
                    DateDs = table.Column<string>(nullable: false),
                    Debit = table.Column<decimal>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    User_Id = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommisionTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommisionTransactions_CommisionTypes_CommisionType_Id",
                        column: x => x.CommisionType_Id,
                        principalTable: "CommisionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommisionTransactions_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Features",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Car_Id = table.Column<int>(nullable: false),
                    FeatureType_Id = table.Column<int>(nullable: false),
                    File = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Value = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Features", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Features_Cars_Car_Id",
                        column: x => x.Car_Id,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Features_FeatureTypes_FeatureType_Id",
                        column: x => x.FeatureType_Id,
                        principalTable: "FeatureTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AttachId = table.Column<int>(nullable: false),
                    AttachType = table.Column<string>(nullable: false),
                    FileName = table.Column<string>(nullable: false),
                    FileType_Id = table.Column<int>(nullable: false),
                    Path = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Files_FileTypes_FileType_Id",
                        column: x => x.FileType_Id,
                        principalTable: "FileTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Branch_Id = table.Column<int>(nullable: true),
                    Date_Dm = table.Column<DateTime>(nullable: false),
                    Date_Ds = table.Column<string>(nullable: true),
                    Invoice_Code = table.Column<string>(nullable: false),
                    PreInvoice_Id = table.Column<int>(nullable: true),
                    State_Id = table.Column<int>(nullable: true),
                    UniqeCode = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Branches_Branch_Id",
                        column: x => x.Branch_Id,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoices_StateSales_State_Id",
                        column: x => x.State_Id,
                        principalTable: "StateSales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PreInvoices",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Branch_Id = table.Column<int>(nullable: true),
                    Date_Dm = table.Column<DateTime>(nullable: false),
                    Date_Ds = table.Column<string>(nullable: true),
                    Invoice_Code = table.Column<int>(nullable: false),
                    Invoice_Id = table.Column<int>(nullable: true),
                    State_Id = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreInvoices_Branches_Branch_Id",
                        column: x => x.Branch_Id,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreInvoices_Invoices_Invoice_Id",
                        column: x => x.Invoice_Id,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreInvoices_StateSales_State_Id",
                        column: x => x.State_Id,
                        principalTable: "StateSales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CommisionType_Id = table.Column<int>(nullable: false),
                    CommitionValue = table.Column<decimal>(nullable: false),
                    Invoice_Id = table.Column<int>(nullable: true),
                    Preinvoice_Id = table.Column<int>(nullable: true),
                    ProductBase_Id = table.Column<int>(nullable: false),
                    Product_Price = table.Column<decimal>(nullable: false),
                    Product_QTY = table.Column<int>(nullable: false),
                    Product_State_Id = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_CommisionTypes_CommisionType_Id",
                        column: x => x.CommisionType_Id,
                        principalTable: "CommisionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Invoices_Invoice_Id",
                        column: x => x.Invoice_Id,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_PreInvoices_Preinvoice_Id",
                        column: x => x.Preinvoice_Id,
                        principalTable: "PreInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_ProductBases_ProductBase_Id",
                        column: x => x.ProductBase_Id,
                        principalTable: "ProductBases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_StateProducts_Product_State_Id",
                        column: x => x.Product_State_Id,
                        principalTable: "StateProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleSales",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Invoice_Id = table.Column<int>(nullable: true),
                    PreInvoiceId = table.Column<int>(nullable: true),
                    UserType_Id = table.Column<int>(nullable: true),
                    User_Id = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleSales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleSales_PreInvoices_PreInvoiceId",
                        column: x => x.PreInvoiceId,
                        principalTable: "PreInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_UserTypes_UserType_Id",
                        column: x => x.UserType_Id,
                        principalTable: "UserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_Invoices_UserType_Id",
                        column: x => x.UserType_Id,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSales_AspNetUsers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_User_Id",
                table: "Contacts",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_User_Id",
                table: "Cars",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CommisionTransactions_CommisionType_Id",
                table: "CommisionTransactions",
                column: "CommisionType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_CommisionTransactions_User_Id",
                table: "CommisionTransactions",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_DeclareLocationCars_Car_Id",
                table: "DeclareLocationCars",
                column: "Car_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_User_Id",
                table: "Drivers",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Features_Car_Id",
                table: "Features",
                column: "Car_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Features_FeatureType_Id",
                table: "Features",
                column: "FeatureType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Files_FileType_Id",
                table: "Files",
                column: "FileType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_Branch_Id",
                table: "Invoices",
                column: "Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_State_Id",
                table: "Invoices",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PreInvoices_Branch_Id",
                table: "PreInvoices",
                column: "Branch_Id");

            migrationBuilder.CreateIndex(
                name: "IX_PreInvoices_Invoice_Id",
                table: "PreInvoices",
                column: "Invoice_Id",
                unique: true,
                filter: "[Invoice_Id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PreInvoices_State_Id",
                table: "PreInvoices",
                column: "State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBundles_ProductId",
                table: "ProductBundles",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CommisionType_Id",
                table: "Products",
                column: "CommisionType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Invoice_Id",
                table: "Products",
                column: "Invoice_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Preinvoice_Id",
                table: "Products",
                column: "Preinvoice_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductBase_Id",
                table: "Products",
                column: "ProductBase_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Product_State_Id",
                table: "Products",
                column: "Product_State_Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSales_PreInvoiceId",
                table: "RoleSales",
                column: "PreInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSales_UserType_Id",
                table: "RoleSales",
                column: "UserType_Id");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSales_User_Id",
                table: "RoleSales",
                column: "User_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TraceLocations_Car_Id",
                table: "TraceLocations",
                column: "Car_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_AspNetUsers_User_Id",
                table: "Contacts",
                column: "User_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductBases_ProductUnits_Unit_Id",
                table: "ProductBases",
                column: "Unit_Id",
                principalTable: "ProductUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
