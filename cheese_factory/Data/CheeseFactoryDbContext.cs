using cheese_factory.Models;
using Microsoft.EntityFrameworkCore;

namespace cheese_factory.Data;

public class CheeseFactoryDbContext : DbContext
{
    public CheeseFactoryDbContext(DbContextOptions<CheeseFactoryDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People => Set<Person>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Feed> Feeds => Set<Feed>();
    public DbSet<CheeseSort> CheeseSorts => Set<CheeseSort>();
    public DbSet<Sector> Sectors => Set<Sector>();
    public DbSet<Animal> Animals => Set<Animal>();
    public DbSet<AnimalMovement> AnimalMovements => Set<AnimalMovement>();
    public DbSet<Ration> Rations => Set<Ration>();
    public DbSet<FeedingFact> FeedingFacts => Set<FeedingFact>();
    public DbSet<VeterinaryInspection> VeterinaryInspections => Set<VeterinaryInspection>();
    public DbSet<Insemination> Inseminations => Set<Insemination>();
    public DbSet<Milking> Milkings => Set<Milking>();
    public DbSet<MilkYield> MilkYields => Set<MilkYield>();
    public DbSet<MilkBatch> MilkBatches => Set<MilkBatch>();
    public DbSet<ProductionBatch> ProductionBatches => Set<ProductionBatch>();
    public DbSet<MilkBatchComposition> MilkBatchCompositions => Set<MilkBatchComposition>();
    public DbSet<FinishedProduct> FinishedProducts => Set<FinishedProduct>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderAssembly> OrderAssemblies => Set<OrderAssembly>();
    public DbSet<Shipment> Shipments => Set<Shipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Человек");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Человек");
            entity.Property(e => e.LastName).HasColumnName("Фамилия").HasMaxLength(100).IsRequired();
            entity.Property(e => e.FirstName).HasColumnName("Имя").HasMaxLength(100).IsRequired();
            entity.Property(e => e.MiddleName).HasColumnName("Отчество").HasMaxLength(100);
            entity.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
            entity.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(250);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("Должность");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Должность");
            entity.Property(e => e.Name).HasColumnName("Название").HasMaxLength(100).IsRequired();
            entity.Property(e => e.ProductionZone).HasColumnName("ПроизводственнаяЗона").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(500);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Сотрудник");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Сотрудник");
            entity.Property(e => e.PersonnelNumber).HasColumnName("ТабельныйНомер").HasMaxLength(50).IsRequired();
            entity.Property(e => e.HireDate).HasColumnName("ДатаПриема").HasColumnType("date").IsRequired();
            entity.Property(e => e.ActivityFlag).HasColumnName("ФлагАктивности").HasMaxLength(20).IsRequired();
            entity.Property(e => e.PersonId).HasColumnName("FK_Человек");
            entity.Property(e => e.PositionId).HasColumnName("FK_Должность");
            entity.HasOne(e => e.Person).WithMany(e => e.Employees).HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Position).WithMany(e => e.Employees).HasForeignKey(e => e.PositionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Пользователь");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Пользователь");
            entity.Property(e => e.Login).HasColumnName("Логин").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("ХешПароля").HasMaxLength(255).IsRequired();
            entity.Property(e => e.SystemRole).HasColumnName("СистемнаяРоль").HasMaxLength(100).IsRequired();
            entity.Property(e => e.ActivityFlag).HasColumnName("ФлагАктивности").HasMaxLength(20).IsRequired();
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Employee).WithMany(e => e.Users).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Feed>(entity =>
        {
            entity.ToTable("Корм");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Корм");
            entity.Property(e => e.Name).HasColumnName("Название").HasMaxLength(150).IsRequired();
            entity.Property(e => e.FeedType).HasColumnName("ВидКорма").HasMaxLength(100).IsRequired();
            entity.Property(e => e.UnitOfMeasure).HasColumnName("ЕдиницаИзмерения").HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<CheeseSort>(entity =>
        {
            entity.ToTable("СортСыра");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_СортСыра");
            entity.Property(e => e.Name).HasColumnName("Название").HasMaxLength(150).IsRequired();
            entity.Property(e => e.AgingPeriodInDays).HasColumnName("СрокВыдержкиВДнях").IsRequired();
            entity.Property(e => e.YieldCoefficient).HasColumnName("КоэффициентВыхода").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(500);
        });

        modelBuilder.Entity<Sector>(entity =>
        {
            entity.ToTable("Сектор");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Сектор");
            entity.Property(e => e.Name).HasColumnName("Название").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Purpose).HasColumnName("Назначение").HasMaxLength(300).IsRequired();
            entity.Property(e => e.AnimalType).HasColumnName("ТипЖивотных").HasMaxLength(100).IsRequired();
            entity.Property(e => e.MilkingFlag).HasColumnName("ПризнакДойного").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Description).HasColumnName("Описание").HasMaxLength(500);
        });

        modelBuilder.Entity<Animal>(entity =>
        {
            entity.ToTable("Животное");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Животное");
            entity.Property(e => e.InventoryNumber).HasColumnName("ИнвентарныйНомер").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Species).HasColumnName("Вид").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Breed).HasColumnName("Порода").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Sex).HasColumnName("Пол").HasMaxLength(20).IsRequired();
            entity.Property(e => e.BirthDate).HasColumnName("ДатаРождения").HasColumnType("date").IsRequired();
            entity.Property(e => e.Weight).HasColumnName("Вес").HasPrecision(10, 3);
            entity.Property(e => e.HealthStatus).HasColumnName("СостояниеЗдоровья").HasMaxLength(150).IsRequired();
            entity.Property(e => e.CurrentStatus).HasColumnName("ТекущийСтатус").HasMaxLength(100).IsRequired();
            entity.Property(e => e.ArrivalDate).HasColumnName("ДатаПоступления").HasColumnType("date").IsRequired();
            entity.Property(e => e.SectorId).HasColumnName("FK_Сектор");
            entity.HasOne(e => e.Sector).WithMany(e => e.Animals).HasForeignKey(e => e.SectorId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AnimalMovement>(entity =>
        {
            entity.ToTable("ПеремещениеЖивотного");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ПеремещениеЖивотного");
            entity.Property(e => e.MovementDate).HasColumnName("ДатаПеремещения").HasColumnType("date").IsRequired();
            entity.Property(e => e.Reason).HasColumnName("Причина").HasMaxLength(300).IsRequired();
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.AnimalId).HasColumnName("FK_Животное");
            entity.Property(e => e.SectorFromId).HasColumnName("FK_Сектор_Откуда");
            entity.Property(e => e.SectorToId).HasColumnName("FK_Сектор_Куда");
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Animal).WithMany(e => e.Movements).HasForeignKey(e => e.AnimalId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SectorFrom).WithMany(e => e.MovementsFrom).HasForeignKey(e => e.SectorFromId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SectorTo).WithMany(e => e.MovementsTo).HasForeignKey(e => e.SectorToId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Employee).WithMany(e => e.AnimalMovements).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ration>(entity =>
        {
            entity.ToTable("Рацион");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Рацион");
            entity.Property(e => e.Name).HasColumnName("Название").HasMaxLength(150).IsRequired();
            entity.Property(e => e.FeedQuantity).HasColumnName("КоличествоКорма").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.FeedingsPerDay).HasColumnName("КоличествоРаздачВСутки").IsRequired();
            entity.Property(e => e.StartDate).HasColumnName("ДатаНачала").HasColumnType("date").IsRequired();
            entity.Property(e => e.EndDate).HasColumnName("ДатаОкончания").HasColumnType("date");
            entity.Property(e => e.SectorId).HasColumnName("FK_Сектор");
            entity.Property(e => e.FeedId).HasColumnName("FK_Корм");
            entity.HasOne(e => e.Sector).WithMany(e => e.Rations).HasForeignKey(e => e.SectorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Feed).WithMany(e => e.Rations).HasForeignKey(e => e.FeedId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FeedingFact>(entity =>
        {
            entity.ToTable("ФактКормления");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ФактКормления");
            entity.Property(e => e.FeedingDate).HasColumnName("ДатаКормления").HasColumnType("date").IsRequired();
            entity.Property(e => e.FeedingTime).HasColumnName("ВремяКормления").HasMaxLength(10).IsRequired();
            entity.Property(e => e.IssuedQuantity).HasColumnName("ВыданноеКоличество").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.RationId).HasColumnName("FK_Рацион");
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Ration).WithMany(e => e.FeedingFacts).HasForeignKey(e => e.RationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Employee).WithMany(e => e.FeedingFacts).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VeterinaryInspection>(entity =>
        {
            entity.ToTable("ВетеринарныйОсмотр");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ВетеринарныйОсмотр");
            entity.Property(e => e.InspectionDate).HasColumnName("ДатаОсмотра").HasColumnType("date").IsRequired();
            entity.Property(e => e.InspectionType).HasColumnName("ТипОсмотра").HasMaxLength(100).IsRequired();
            entity.Property(e => e.FinalHealthStatus).HasColumnName("ИтоговыйСтатусЗдоровья").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Prescriptions).HasColumnName("Назначения").HasMaxLength(1000);
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.AnimalId).HasColumnName("FK_Животное");
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Animal).WithMany(e => e.VeterinaryInspections).HasForeignKey(e => e.AnimalId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Employee).WithMany(e => e.VeterinaryInspections).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Insemination>(entity =>
        {
            entity.ToTable("Осеменение");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Осеменение");
            entity.Property(e => e.InseminationDate).HasColumnName("ДатаОсеменения").HasColumnType("date").IsRequired();
            entity.Property(e => e.GeneticMaterial).HasColumnName("ГенетическийМатериал").HasMaxLength(300).IsRequired();
            entity.Property(e => e.PregnancyResult).HasColumnName("РезультатСтельности").HasMaxLength(100);
            entity.Property(e => e.ResultCheckDate).HasColumnName("ДатаПроверкиРезультата").HasColumnType("date");
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.AnimalId).HasColumnName("FK_Животное");
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Animal).WithMany(e => e.Inseminations).HasForeignKey(e => e.AnimalId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Employee).WithMany(e => e.Inseminations).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Milking>(entity =>
        {
            entity.ToTable("Дойка");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Дойка");
            entity.Property(e => e.MilkingDate).HasColumnName("ДатаДойки").HasColumnType("date").IsRequired();
            entity.Property(e => e.StartTime).HasColumnName("ВремяНачала").HasMaxLength(10).IsRequired();
            entity.Property(e => e.EndTime).HasColumnName("ВремяОкончания").HasMaxLength(10);
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.SectorId).HasColumnName("FK_Сектор");
            entity.Property(e => e.EmployeeId).HasColumnName("FK_Сотрудник");
            entity.HasOne(e => e.Sector).WithMany(e => e.Milkings).HasForeignKey(e => e.SectorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Employee).WithMany(e => e.Milkings).HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MilkYield>(entity =>
        {
            entity.ToTable("Удой");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Удой");
            entity.Property(e => e.MilkVolume).HasColumnName("ОбъемМолока").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.MilkingId).HasColumnName("FK_Дойка");
            entity.Property(e => e.AnimalId).HasColumnName("FK_Животное");
            entity.HasOne(e => e.Milking).WithMany(e => e.MilkYields).HasForeignKey(e => e.MilkingId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Animal).WithMany(e => e.MilkYields).HasForeignKey(e => e.AnimalId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MilkBatch>(entity =>
        {
            entity.ToTable("ПартияМолока");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ПартияМолока");
            entity.Property(e => e.BatchNumber).HasColumnName("НомерПартии").HasMaxLength(50).IsRequired();
            entity.Property(e => e.FormationDate).HasColumnName("ДатаФормирования").HasColumnType("date").IsRequired();
            entity.Property(e => e.TotalVolume).HasColumnName("ОбщийОбъем").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.QualityCategory).HasColumnName("КатегорияКачества").HasMaxLength(100).IsRequired();
            entity.Property(e => e.BatchStatus).HasColumnName("СтатусПартии").HasMaxLength(100).IsRequired();
            entity.Property(e => e.RejectionReason).HasColumnName("ПричинаБрака").HasMaxLength(500);
            entity.Property(e => e.MilkingId).HasColumnName("FK_Дойка");
            entity.HasOne(e => e.Milking).WithMany(e => e.MilkBatches).HasForeignKey(e => e.MilkingId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductionBatch>(entity =>
        {
            entity.ToTable("ПроизводственнаяПартия");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ПроизводственнаяПартия");
            entity.Property(e => e.BatchNumber).HasColumnName("НомерПартии").HasMaxLength(50).IsRequired();
            entity.Property(e => e.StartDate).HasColumnName("ДатаНачала").HasColumnType("date").IsRequired();
            entity.Property(e => e.PlannedReadyDate).HasColumnName("ДатаПлановойГотовности").HasColumnType("date").IsRequired();
            entity.Property(e => e.ActualReadyDate).HasColumnName("ДатаФактическойГотовности").HasColumnType("date");
            entity.Property(e => e.PlannedWeight).HasColumnName("ПлановыйВес").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.ActualWeight).HasColumnName("ФактическийВес").HasPrecision(10, 3);
            entity.Property(e => e.AgingStatus).HasColumnName("СтатусСозревания").HasMaxLength(100).IsRequired();
            entity.Property(e => e.BatchStatus).HasColumnName("СтатусПартии").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.CheeseSortId).HasColumnName("FK_СортСыра");
            entity.Property(e => e.TechnologistEmployeeId).HasColumnName("FK_Сотрудник_Технолог");
            entity.Property(e => e.CheeseMakerEmployeeId).HasColumnName("FK_Сотрудник_Сыродел");
            entity.HasOne(e => e.CheeseSort).WithMany(e => e.ProductionBatches).HasForeignKey(e => e.CheeseSortId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.TechnologistEmployee).WithMany(e => e.ProductionBatchesAsTechnologist).HasForeignKey(e => e.TechnologistEmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.CheeseMakerEmployee).WithMany(e => e.ProductionBatchesAsCheeseMaker).HasForeignKey(e => e.CheeseMakerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MilkBatchComposition>(entity =>
        {
            entity.ToTable("СоставПартииМолока");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_СоставПартииМолока");
            entity.Property(e => e.MilkVolume).HasColumnName("ОбъемМолока").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.ProductionBatchId).HasColumnName("FK_ПроизводственнаяПартия");
            entity.Property(e => e.MilkBatchId).HasColumnName("FK_ПартияМолока");
            entity.HasOne(e => e.ProductionBatch).WithMany(e => e.MilkBatchCompositions).HasForeignKey(e => e.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.MilkBatch).WithMany(e => e.MilkBatchCompositions).HasForeignKey(e => e.MilkBatchId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FinishedProduct>(entity =>
        {
            entity.ToTable("ГотовыйПродукт");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ГотовыйПродукт");
            entity.Property(e => e.PackageNumber).HasColumnName("НомерУпаковки").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Weight).HasColumnName("Вес").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.PackagingDate).HasColumnName("ДатаУпаковки").HasColumnType("date").IsRequired();
            entity.Property(e => e.ExpirationDate).HasColumnName("СрокГодностиДо").HasColumnType("date").IsRequired();
            entity.Property(e => e.CurrentStatus).HasColumnName("ТекущийСтатус").HasMaxLength(100).IsRequired();
            entity.Property(e => e.StoragePlace).HasColumnName("МестоХранения").HasMaxLength(150).IsRequired();
            entity.Property(e => e.AccountingPrice).HasColumnName("ЦенаУчетная").HasPrecision(18, 2);
            entity.Property(e => e.ProductionBatchId).HasColumnName("FK_ПроизводственнаяПартия");
            entity.Property(e => e.PackerEmployeeId).HasColumnName("FK_Сотрудник_Упаковщик");
            entity.HasOne(e => e.ProductionBatch).WithMany(e => e.FinishedProducts).HasForeignKey(e => e.ProductionBatchId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.PackerEmployee).WithMany(e => e.PackedProducts).HasForeignKey(e => e.PackerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Покупатель");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Покупатель");
            entity.Property(e => e.CustomerType).HasColumnName("ТипПокупателя").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Name).HasColumnName("Наименование").HasMaxLength(200).IsRequired();
            entity.Property(e => e.LegalType).HasColumnName("ТипЛица").HasMaxLength(100);
            entity.Property(e => e.TaxNumber).HasColumnName("ИНН").HasMaxLength(30);
            entity.Property(e => e.ContactPerson).HasColumnName("КонтактноеЛицо").HasMaxLength(150);
            entity.Property(e => e.Phone).HasColumnName("Телефон").HasMaxLength(30);
            entity.Property(e => e.Address).HasColumnName("Адрес").HasMaxLength(250);
            entity.Property(e => e.DeliverySchedule).HasColumnName("ГрафикПоставки").HasMaxLength(300);
            entity.Property(e => e.ActivityFlag).HasColumnName("ФлагАктивности").HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.ToTable("Договор");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Договор");
            entity.Property(e => e.ContractNumber).HasColumnName("НомерДоговора").HasMaxLength(50).IsRequired();
            entity.Property(e => e.StartDate).HasColumnName("ДатаНачала").HasColumnType("date").IsRequired();
            entity.Property(e => e.EndDate).HasColumnName("ДатаОкончания").HasColumnType("date");
            entity.Property(e => e.ContractScan).HasColumnName("СканДоговора").HasMaxLength(300);
            entity.Property(e => e.Requisites).HasColumnName("Реквизиты").HasMaxLength(1000);
            entity.Property(e => e.ContractStatus).HasColumnName("СтатусДоговора").HasMaxLength(100).IsRequired();
            entity.Property(e => e.CustomerId).HasColumnName("FK_Покупатель");
            entity.HasOne(e => e.Customer).WithMany(e => e.Contracts).HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Заказ");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Заказ");
            entity.Property(e => e.OrderNumber).HasColumnName("НомерЗаказа").HasMaxLength(50).IsRequired();
            entity.Property(e => e.OrderDate).HasColumnName("ДатаЗаказа").HasColumnType("date").IsRequired();
            entity.Property(e => e.PlannedShipmentDate).HasColumnName("ДатаПлановойОтгрузки").HasColumnType("date");
            entity.Property(e => e.DeliveryMethod).HasColumnName("СпособДоставки").HasMaxLength(100);
            entity.Property(e => e.OrderStatus).HasColumnName("СтатусЗаказа").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PaymentStatus).HasColumnName("СтатусОплаты").HasMaxLength(100).IsRequired();
            entity.Property(e => e.OrderAmount).HasColumnName("СуммаЗаказа").HasPrecision(18, 2);
            entity.Property(e => e.PaymentAmount).HasColumnName("СуммаОплаты").HasPrecision(18, 2);
            entity.Property(e => e.PaymentDate).HasColumnName("ДатаОплаты").HasColumnType("date");
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.CustomerId).HasColumnName("FK_Покупатель");
            entity.Property(e => e.ContractId).HasColumnName("FK_Договор");
            entity.Property(e => e.ManagerEmployeeId).HasColumnName("FK_Сотрудник_Менеджер");
            entity.HasOne(e => e.Customer).WithMany(e => e.Orders).HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Contract).WithMany(e => e.Orders).HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.ManagerEmployee).WithMany(e => e.ManagedOrders).HasForeignKey(e => e.ManagerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("ПозицияЗаказа");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_ПозицияЗаказа");
            entity.Property(e => e.RequestedWeight).HasColumnName("ЗапрошенныйВес").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.PackageQuantity).HasColumnName("КоличествоУпаковок");
            entity.Property(e => e.UnitPrice).HasColumnName("ЦенаЗаЕдиницу").HasPrecision(18, 2);
            entity.Property(e => e.ItemAmount).HasColumnName("СуммаПозиции").HasPrecision(18, 2);
            entity.Property(e => e.OrderId).HasColumnName("FK_Заказ");
            entity.Property(e => e.CheeseSortId).HasColumnName("FK_СортСыра");
            entity.HasOne(e => e.Order).WithMany(e => e.OrderItems).HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.CheeseSort).WithMany(e => e.OrderItems).HasForeignKey(e => e.CheeseSortId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderAssembly>(entity =>
        {
            entity.ToTable("СборкаЗаказа");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_СборкаЗаказа");
            entity.Property(e => e.AssemblyDate).HasColumnName("ДатаСборки").HasColumnType("date").IsRequired();
            entity.Property(e => e.QuantityTransferred).HasColumnName("КоличествоПередано").IsRequired();
            entity.Property(e => e.WeightTransferred).HasColumnName("ВесПередано").HasPrecision(10, 3).IsRequired();
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.OrderItemId).HasColumnName("FK_ПозицияЗаказа");
            entity.Property(e => e.FinishedProductId).HasColumnName("FK_ГотовыйПродукт");
            entity.Property(e => e.WarehousemanEmployeeId).HasColumnName("FK_Сотрудник_Кладовщик");
            entity.HasOne(e => e.OrderItem).WithMany(e => e.OrderAssemblies).HasForeignKey(e => e.OrderItemId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FinishedProduct).WithMany(e => e.OrderAssemblies).HasForeignKey(e => e.FinishedProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.WarehousemanEmployee).WithMany(e => e.OrderAssemblies).HasForeignKey(e => e.WarehousemanEmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("Отгрузка");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID_Отгрузка");
            entity.Property(e => e.ShipmentDate).HasColumnName("ДатаОтгрузки").HasColumnType("date").IsRequired();
            entity.Property(e => e.DeliveryMethod).HasColumnName("СпособДоставки").HasMaxLength(100).IsRequired();
            entity.Property(e => e.VeterinaryCertificateNumber).HasColumnName("НомерВетСвидетельства").HasMaxLength(100);
            entity.Property(e => e.ShipmentStatus).HasColumnName("СтатусОтгрузки").HasMaxLength(100).IsRequired();
            entity.Property(e => e.ActualDeliveryCost).HasColumnName("ФактическаяСтоимостьДоставки").HasPrecision(18, 2);
            entity.Property(e => e.Note).HasColumnName("Примечание").HasMaxLength(500);
            entity.Property(e => e.OrderId).HasColumnName("FK_Заказ");
            entity.Property(e => e.DriverEmployeeId).HasColumnName("FK_Сотрудник_Водитель");
            entity.Property(e => e.WarehousemanEmployeeId).HasColumnName("FK_Сотрудник_Кладовщик");
            entity.HasOne(e => e.Order).WithMany(e => e.Shipments).HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.DriverEmployee).WithMany(e => e.ShipmentsAsDriver).HasForeignKey(e => e.DriverEmployeeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.WarehousemanEmployee).WithMany(e => e.ShipmentsAsWarehouseman).HasForeignKey(e => e.WarehousemanEmployeeId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
