using SQLite;
using SQLiteNetExtensions.Attributes;
namespace PlayWithSQLITE.Models;

// 💡 שלב 1 (ראו מדריך 01 ותרשים ERD):
// - אילו מרחבי שמות (using directives) יש לייבא?
// - מחלקה זו היא טבלת הגישור (Junction Table) השוברת את קשר ה-M:N בין Students ל-Courses.
//   כיצד ממפים אותה לטבלה בשם "Enrollments"?
[Table("Enrollments")]
public class Enrollment
{
    [PrimaryKey, AutoIncrement] 
    public int Id { get; set; }

    [ForeignKey(typeof(Student))]
    public int StudentId { get; set; }

    [ForeignKey(typeof(Course))]
    public int CourseId { get; set; }

    public DateTime EnrollmentDate { get; set; } = DateTime.Now;

    
    public double? Grade { get; set; }

    // האם שולמו דמי הרישום לקורס
    public bool IsPaid { get; set; } = true;

    
    [ManyToOne]
    public Student? Student { get; set; }
    [ManyToOne]
    public Course? Course { get; set; }
}
