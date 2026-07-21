// Program.cs (فایل واحد - شامل تمام لایه‌ها)

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// ================== APP BOOTSTRAP ==================
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<EmploeeyRepository>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();


// ================== ENTITY ==================
[Table("Emploeey")]
public class Emploeey
{
    [Key, Column(Order = 0)] public int Personel { get; set; }
    [Key, Column(Order = 1)] public int Mon { get; set; }

    [Required, MaxLength(10)]  public string PreName { get; set; } = "";
    [Required, MaxLength(20)]  public string Name { get; set; } = "";
    [Required, MaxLength(25)]  public string Family { get; set; } = "";
    [Required, MaxLength(50)]  public string EngName { get; set; } = "";
    [Required, MaxLength(50)]  public string EngFamily { get; set; } = "";
    [Required, MaxLength(50)]  public string EngFatherName { get; set; } = "";
    [Required, MaxLength(20)]  public string Father { get; set; } = "";
    [Required, MaxLength(10)]  public string DateOfBirth { get; set; } = "";
    [Required, MaxLength(20)]  public string PlaceOfBirth { get; set; } = "";
    [Required, MaxLength(15)]  public string MahalSodor { get; set; } = "";
    [Required, MaxLength(10)]  public string TarikhSodor { get; set; } = "";
    [Required, MaxLength(20)]  public string ShomarMosalsal { get; set; } = "";
    [Required, MaxLength(10)]  public string Sex { get; set; } = "";
    [Required, MaxLength(15)]  public string NumShenas { get; set; } = "";
    public int SectionNum { get; set; }
    public int CenterNum { get; set; }
    public int CenterBim { get; set; }
    public int CenterBank { get; set; }
    [Required, MaxLength(20)]  public string AccountNum { get; set; } = "";
    [Required, MaxLength(20)]  public string AccountNum2 { get; set; } = "";
    [Required, MaxLength(15)]  public string Account { get; set; } = "";
    public int NationalNum { get; set; }
    [Required, MaxLength(20)]  public string NationalCode { get; set; } = "";
    public int CenterTax { get; set; }
    public int CardAbsent { get; set; }
    [Required, MaxLength(10)]  public string DateOfEmploeey { get; set; } = "";
    [Required, MaxLength(9)]   public string BimehNumber { get; set; } = "";
    [Required, MaxLength(10)]  public string DateOfCut { get; set; } = "";
    [Required, MaxLength(20)]  public string NezamStatus { get; set; } = "";
    [Required, MaxLength(15)]  public string TelNumber { get; set; } = "";
    [Required, MaxLength(15)]  public string MobileNumber { get; set; } = "";
    [Required, MaxLength(15)]  public string FaxNumber { get; set; } = "";
    [Required, MaxLength(200)] public string Address { get; set; } = "";
    public int CityNumber { get; set; }
    [Required, MaxLength(10)]  public string BimehTarikhShoro { get; set; } = "";
    [Required, MaxLength(10)]  public string BimehTarikhPayan { get; set; } = "";
    public int ActiveOrNo { get; set; }
    public int VahedNum { get; set; }
    public int PlaceNum { get; set; }
    [Required, MaxLength(15)]  public string NoteBookWorkedNum { get; set; } = "";
    public int EndEmploeeyOk { get; set; }
    public int DaysForEachYear { get; set; }
    [Required, MaxLength(10)]  public string PreGenNo { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")] public decimal WorkedOutOfCompany { get; set; }
    [Required, MaxLength(10)]  public string PostCode { get; set; } = "";
    public int TaxGraduationCode { get; set; }
    public int TaxAssuranceTypeCode { get; set; }
    [Required, MaxLength(15)]  public string TaxAssuranceTypeTitle { get; set; } = "";
    public int EmpStatusNum { get; set; }
    [Required, MaxLength(30)]  public string Field { get; set; } = "";
    [MaxLength(200)]           public string EnglishAddress { get; set; } = "";
    [MaxLength(50)]            public string EnglishField { get; set; } = "";
    public byte[]? Picture { get; set; }

    public ICollection<Dependency> Dependencies { get; set; } = new List<Dependency>();
    public ICollection<PersonelDegree> PersonelDegrees { get; set; } = new List<PersonelDegree>();
}

// زیرفرم وابستگان (script.sql:7860-7880)
[Table("Dependencies")]
public class Dependency
{
    [Key, Column(Order = 0)] public int Personel { get; set; }
    [Key, Column(Order = 1)] public int Mon { get; set; }
    [Key, Column(Order = 2)] public int Radif { get; set; }

    public int FamilyNumber { get; set; }
    [Required, MaxLength(15)] public string Name { get; set; } = "";
    [Required, MaxLength(25)] public string Family { get; set; } = "";
    [Required, MaxLength(15)] public string NumShenas { get; set; } = "";
    public int PersonelDependence { get; set; }
    [Required, MaxLength(10)] public string DateOfBirth { get; set; } = "";
    [Required, MaxLength(50)] public string EngName { get; set; } = "";
    [Required, MaxLength(50)] public string EngFamily { get; set; } = "";
    public int Effective { get; set; }
    [Required, MaxLength(10)] public string GregorianDateOfBirth { get; set; } = "";
}

// زیرفرم مدارک تحصیلی (script.sql:693-713)
[Table("PersonelDegree")]
public class PersonelDegree
{
    [Key, Column(Order = 0)] public int Personel { get; set; }
    [Key, Column(Order = 1)] public int Mon { get; set; }
    [Key, Column(Order = 2)] public int Radif { get; set; }

    public int DegreeNumber { get; set; }
    [Required, MaxLength(40)] public string Field { get; set; } = "";
    public int CityNumber { get; set; }
    [Required, MaxLength(50)] public string SchoolOrUniversity { get; set; } = "";
    [Required, MaxLength(10)] public string DateFrom { get; set; } = "";
    [Required, MaxLength(10)] public string DateTo { get; set; } = "";
    [Required, MaxLength(50)] public string EnglishSchoolOrUniversity { get; set; } = "";
    [Required, MaxLength(50)] public string EnglishField { get; set; } = "";
    [Required, MaxLength(10)] public string GregorianDateFrom { get; set; } = "";
    [Required, MaxLength(10)] public string GregorianDateTo { get; set; } = "";
}


// ================== DBCONTEXT ==================
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Emploeey> Emploeeys => Set<Emploeey>();
    public DbSet<Dependency> Dependencies => Set<Dependency>();
    public DbSet<PersonelDegree> PersonelDegrees => Set<PersonelDegree>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Emploeey>().HasKey(e => new { e.Personel, e.Mon });
        mb.Entity<Dependency>().HasKey(d => new { d.Personel, d.Mon, d.Radif });
        mb.Entity<PersonelDegree>().HasKey(p => new { p.Personel, p.Mon, p.Radif });

        mb.Entity<Emploeey>()
            .HasMany(e => e.Dependencies)
            .WithOne()
            .HasForeignKey(d => new { d.Personel, d.Mon });

        mb.Entity<Emploeey>()
            .HasMany(e => e.PersonelDegrees)
            .WithOne()
            .HasForeignKey(p => new { p.Personel, p.Mon });
    }
}


// ================== REPOSITORY ==================
public class EmploeeyRepository(AppDbContext db)
{
    public Task<List<Emploeey>> GetAllAsync() =>
        db.Emploeeys.AsNoTracking()
          .Include(e => e.Dependencies)
          .Include(e => e.PersonelDegrees)
          .ToListAsync();

    public Task<Emploeey?> GetAsync(int personel, int mon) =>
        db.Emploeeys.Include(e => e.Dependencies)
                    .Include(e => e.PersonelDegrees)
                    .FirstOrDefaultAsync(e => e.Personel == personel && e.Mon == mon);

    public async Task AddAsync(Emploeey e)
    {
        db.Emploeeys.Add(e);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Emploeey e)
    {
        db.Emploeeys.Update(e);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int personel, int mon)
    {
        var e = await db.Emploeeys.FindAsync(personel, mon);
        if (e is not null) { db.Emploeeys.Remove(e); await db.SaveChangesAsync(); }
    }
}


// ================== CONTROLLER ==================
[ApiController, Route("api/[controller]")]
public class EmploeeyController(EmploeeyRepository repo) : ControllerBase
{
    [HttpGet]
    public Task<List<Emploeey>> GetAll() => repo.GetAllAsync();

    [HttpGet("{personel}/{mon}")]
    public async Task<IActionResult> Get(int personel, int mon) =>
        await repo.GetAsync(personel, mon) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(Emploeey e)
    {
        await repo.AddAsync(e);
        return CreatedAtAction(nameof(Get), new { e.Personel, e.Mon }, e);
    }

    [HttpPut("{personel}/{mon}")]
    public async Task<IActionResult> Update(int personel, int mon, Emploeey e)
    {
        if (e.Personel != personel || e.Mon != mon) return BadRequest();
        await repo.UpdateAsync(e);
        return NoContent();
    }

    [HttpDelete("{personel}/{mon}")]
    public async Task<IActionResult> Delete(int personel, int mon)
    {
        await repo.DeleteAsync(personel, mon);
        return NoContent();
    }
}
