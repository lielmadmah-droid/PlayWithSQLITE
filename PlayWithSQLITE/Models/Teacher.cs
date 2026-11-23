using SQLite;
using SQLiteNetExtensions.Attributes;

namespace PlayWithSQLITE.Models;

// 💡 שלב 1 (ראו מדריך 01 ותרשים ERD):
// - אילו שני מרחבי שמות (using directives) יש לייבא לאחר התקנת החבילות היציבות?
// - כיצד נסמן ל-SQLite שמחלקה זו מייצגת טבלה ייעודית בשם "Teachers"?
[Table("Teacher")]
public class Teacher
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [NotNull, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Department { get; set; } = string.Empty;

    [ManyToMany(typeof(Enrollment), CascadeOperations = CascadeOperation.CascadeRead | CascadeOperation.CascadeInsert)]

    public List<Course> Courses { get; set; } = new();

    [Ignore]
    public string DisplayInfo => $"{FullName} ({Department})";
}
