using LinqConsoleLab.EN.Data;

namespace LinqConsoleLab.EN.Exercises;

using static UniversityData;

public sealed class LinqExercises
{
    /// <summary>
    /// Task:
    /// Find all students who live in Warsaw.
    /// Return the index number, full name, and city.
    ///
    /// SQL:
    /// SELECT IndexNumber, FirstName, LastName, City
    /// FROM Students
    /// WHERE City = 'Warsaw';
    /// </summary>
    public IEnumerable<object> Task01_StudentsFromWarsaw() {
        var query = from s in Students
            where s.City.Equals("Warsaw")
            select new { s.IndexNumber, s.FirstName, s.LastName, s.City };
        
        // var query = from s in Students
        //     where s.City.Equals("Warsaw")
        //     select $"{s.IndexNumber}, {s.FirstName}, {s.LastName}, {s.City}";
        
        // var query = Students.Where(s => s.City.Equals("Warsaw"))
        //     .Select(s => $"{s.IndexNumber}, {s.FirstName}, {s.LastName}, {s.City}");

        return query;
    }

    /// <summary>
    /// Task:
    /// Build a list of all student email addresses.
    /// Use projection so that you do not return whole objects.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Students;
    /// </summary>
    public IEnumerable<object> Task02_StudentEmailAddresses() {
        var query = Students.Select(s => s.Email);
        
        return query;
    }

    /// <summary>
    /// Task:
    /// Sort students alphabetically by last name and then by first name.
    /// Return the index number and full name.
    ///
    /// SQL:
    /// SELECT IndexNumber, FirstName, LastName
    /// FROM Students
    /// ORDER BY LastName, FirstName;
    /// </summary>
    public IEnumerable<object> Task03_StudentsSortedAlphabetically() {
        return Students
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => new { s.IndexNumber, s.FirstName, s.LastName });
    }

    /// <summary>
    /// Task:
    /// Find the first course from the Analytics category.
    /// If such a course does not exist, return a text message.
    ///
    /// SQL:
    /// SELECT TOP 1 Title, StartDate
    /// FROM Courses
    /// WHERE Category = 'Analytics';
    /// </summary>
    public IEnumerable<object> Task04_FirstAnalyticsCourse() {
        // var res = Courses
        //     .Where(c => c.Category == "Analytics")
        //     .Take(1)
        //     .Select(c => new { c.Title, c.StartDate })
        //     .ToList(); // force execution of query
        
        var res = Courses
            .Where(c => c.Category == "Analytics")
            .Select(c => new { c.Title, c.StartDate })
            .FirstOrDefault(); // force execution of query
        
        string[] fallback = [ "Course does not exist" ];
        // return query.Any() ? query : fallback;
        // return res.Count > 0 ? res : fallback;
        return res != null ? [ res ] : fallback;

    }

    /// <summary>
    /// Task:
    /// Check whether there is at least one inactive enrollment in the data set.
    /// Return one line with a True/False or Yes/No answer.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Enrollments
    ///     WHERE IsActive = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<object> Task05_IsThereAnyInactiveEnrollment() {
        // var res = Enrollments.Where(e => !e.IsActive).Take(1).ToList();
        // return [ res.Count > 0 ];

        return [ Enrollments.Any(e => !e.IsActive) ];
    }

    /// <summary>
    /// Task:
    /// Check whether every lecturer has a department assigned.
    /// Use a method that validates the condition for the whole collection.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Department)
    /// THEN 1 ELSE 0 END
    /// FROM Lecturers;
    /// </summary>
    public IEnumerable<object> Task06_DoAllLecturersHaveDepartment() {
        // return [ Lecturers.Count() == Lecturers.Count(l => l.Department != null) ];

        // Lecturers.Department can't be null anyway
        return [Lecturers.All(l => l.Department != "")];
    }

    /// <summary>
    /// Task:
    /// Count how many active enrollments exist in the system.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Enrollments
    /// WHERE IsActive = 1;
    /// </summary>
    public IEnumerable<object> Task07_CountActiveEnrollments() {
        return [ Enrollments.Count(e => e.IsActive) ];
    }

    /// <summary>
    /// Task:
    /// Return a sorted list of distinct student cities.
    ///
    /// SQL:
    /// SELECT DISTINCT City
    /// FROM Students
    /// ORDER BY City;
    /// </summary>
    public IEnumerable<object> Task08_DistinctStudentCities() {
        return Students.Select(s => s.City).Distinct().Order();
    }

    /// <summary>
    /// Task:
    /// Return the three newest enrollments.
    /// Show the enrollment date, student identifier, and course identifier.
    ///
    /// SQL:
    /// SELECT TOP 3 EnrollmentDate, StudentId, CourseId
    /// FROM Enrollments
    /// ORDER BY EnrollmentDate DESC;
    /// </summary>
    public IEnumerable<object> Task09_ThreeNewestEnrollments() {
        return Enrollments
            .OrderByDescending(e => e.EnrollmentDate)
            .Take(3)
            .Select(e => new { e.EnrollmentDate, e.StudentId, e.CourseId });
    }

    /// <summary>
    /// Task:
    /// Implement simple pagination for the course list.
    /// Assume a page size of 2 and return the second page of data.
    ///
    /// SQL:
    /// SELECT Title, Category
    /// FROM Courses
    /// ORDER BY Title
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<object> Task10_SecondPageOfCourses() {
        return Courses
            .OrderBy(c => c.Title).Skip(2).Take(2)
            .Select(c => new { c.Title, c.Category });
    }

    /// <summary>
    /// Task:
    /// Join students with enrollments by StudentId.
    /// Return the full student name and the enrollment date.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, e.EnrollmentDate
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId;
    /// </summary>
    public IEnumerable<object> Task11_JoinStudentsWithEnrollments() {
        return Students.Join(
            Enrollments, s => s.Id, e => e.StudentId,
            (s, e) => new { s.FirstName, s.LastName, e.EnrollmentDate }
        );
    }

    /// <summary>
    /// Task:
    /// Prepare all student-course pairs based on enrollments.
    /// Use an approach that flattens the data into a single result sequence.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, c.Title
    /// FROM Enrollments e
    /// JOIN Students s ON s.Id = e.StudentId
    /// JOIN Courses c ON c.Id = e.CourseId;
    /// </summary>
    public IEnumerable<object> Task12_StudentCoursePairs() {
        // return Enrollments.Join(Students,
        //     e => e.StudentId, s => s.Id,
        //     (e, s) => new { e, s }
        // ).Join(Courses,
        //     es => es.e.CourseId, c => c.Id,
        //     (es, c) => new { es.s.FirstName, es.s.LastName, c.Title }
        // );

        return from e in Enrollments
               join s in Students on e.StudentId equals s.Id
               join c in Courses on e.CourseId equals c.Id
               select new { s.FirstName, s.LastName, c.Title };
    }

    /// <summary>
    /// Task:
    /// Group enrollments by course and return the course title
    /// together with the number of enrollments.
    ///
    /// SQL:
    /// SELECT c.Title, COUNT(*)
    /// FROM Enrollments e
    /// JOIN Courses c ON c.Id = e.CourseId
    /// GROUP BY c.Title;
    /// </summary>
    public IEnumerable<object> Task13_GroupEnrollmentsByCourse() {
        return Enrollments
            .Join(Courses, e => e.CourseId, c => c.Id, ((e, c) => c))
            .GroupBy(c => c.Title)
            .Select(g => new { Title = g.Key, Count = g.Count() });
    }

    /// <summary>
    /// Task:
    /// Calculate the average final grade for each course.
    /// Ignore records where the final grade is null.
    ///
    /// SQL:
    /// SELECT c.Title, AVG(e.FinalGrade)
    /// FROM Enrollments e
    /// JOIN Courses c ON c.Id = e.CourseId
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY c.Title;
    /// </summary>
    public IEnumerable<object> Task14_AverageGradePerCourse() {
        return Enrollments
            .Join(Courses, e => e.CourseId, c => c.Id, (e, c) => new { e, c})
            .Where(ec => ec.e.FinalGrade != null)
            .GroupBy(ec => ec.c.Title)
            .Select(g => new { Title = g.Key, Average = g.Average(ec => ec.e.FinalGrade) });
    }

    /// <summary>
    /// Task:
    /// For each lecturer, count how many courses are assigned to that lecturer.
    /// Return the full lecturer name and the course count.
    ///
    /// SQL:
    /// SELECT l.FirstName, l.LastName, COUNT(c.Id)
    /// FROM Lecturers l
    /// LEFT JOIN Courses c ON c.LecturerId = l.Id
    /// GROUP BY l.FirstName, l.LastName;
    /// </summary>
    public IEnumerable<object> Task15_LecturersAndCourseCounts() {
        return Lecturers
            .LeftJoin(Courses, l => l.Id, c => c.LecturerId, (l, c) => new { l, c })
            .GroupBy(lc => new { lc.l.FirstName, lc.l.LastName })
            .Select(g => new { g.Key.FirstName, g.Key.LastName, Count = g.Count() });
    }

    /// <summary>
    /// Task:
    /// For each student, find the highest final grade.
    /// Skip students who do not have any graded enrollment yet.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, MAX(e.FinalGrade)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY s.FirstName, s.LastName;
    /// </summary>
    public IEnumerable<object> Task16_HighestGradePerStudent() {
        return Students
            .Join(Enrollments, s => s.Id, e => e.StudentId, (s, e) => new { s, e })
            .Where(se => se.e.FinalGrade != null)
            .GroupBy(se => new { se.s.FirstName, se.s.LastName })
            .Select(g => new {
                g.Key.FirstName, g.Key.LastName, Max = g.Max(se => se.e.FinalGrade)
            });
    }

    /// <summary>
    /// Challenge:
    /// Find students who have more than one active enrollment.
    /// Return the full name and the number of active courses.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, COUNT(*)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.IsActive = 1
    /// GROUP BY s.FirstName, s.LastName
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<object> Challenge01_StudentsWithMoreThanOneActiveCourse() {
        return Students
            .Join(Enrollments, s => s.Id, e => e.StudentId, (s, e) => new { s, e })
            .Where(se => se.e.IsActive)
            .GroupBy(se => new { se.s.FirstName, se.s.LastName })
            .Where(g => g.Count() > 1)
            .Select(g => new {
                g.Key.FirstName, g.Key.LastName, Count = g.Count()
            });
    }

    /// <summary>
    /// Challenge:
    /// List the courses that start in April 2026 and
    /// do not have any final grades assigned yet.
    ///
    /// SQL:
    /// SELECT c.Title
    /// FROM Courses c
    /// JOIN Enrollments e ON c.Id = e.CourseId
    /// WHERE MONTH(c.StartDate) = 4 AND YEAR(c.StartDate) = 2026
    /// GROUP BY c.Title
    /// HAVING SUM(CASE WHEN e.FinalGrade IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<object> Challenge02_AprilCoursesWithoutFinalGrades() {

        return Courses
            .Join(Enrollments, c => c.Id, e => e.CourseId, (c, e) => new { c, e })
         // .Where(ce => ce.c.StartDate.Month == 4 && ce.c.StartDate.Year == 2026)
            .Where(ce => ce.c.StartDate is { Month: 4, Year: 2026 })
            .GroupBy(ce => ce.c.Title)
         // .Where(g => g.Sum(ce => ce.e.FinalGrade is not null ? 1 : 0) == 0)
            .Where(g => g.All(ce => ce.e.FinalGrade is null))
            .Select(g => new { Title = g.Key });
    }

    /// <summary>
    /// Challenge:
    /// Calculate the average final grade for every lecturer across all of their courses.
    /// Ignore missing grades but still keep the lecturers in mind as the reporting dimension.
    ///
    /// SQL:
    /// SELECT l.FirstName, l.LastName, AVG(e.FinalGrade)
    /// FROM Lecturers l
    /// LEFT JOIN Courses c ON c.LecturerId = l.Id
    /// LEFT JOIN Enrollments e ON e.CourseId = c.Id
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY l.FirstName, l.LastName;
    /// </summary>
    public IEnumerable<object> Challenge03_LecturersAndAverageGradeAcrossTheirCourses() {
        return Lecturers
            .LeftJoin(Courses, l => l.Id, c => c.LecturerId, (l, c) => new { l, c })
            .LeftJoin(Enrollments, lc => lc.c.Id, e => e.CourseId, (lc, e) => new { lc, e })
            .Where(lce => lce.e.FinalGrade != null)
            .GroupBy(lc_e => new { lc_e.lc.l.FirstName, lc_e.lc.l.LastName })
            .Select(g => new {
                g.Key.FirstName, g.Key.LastName,
                Average = Math.Round((double)g.Average(lc_e => lc_e.e?.FinalGrade), 2)
            });
    }

    /// <summary>
    /// Challenge:
    /// Show student cities and the number of active enrollments
    /// created by students from each city.
    /// Sort the result by the active enrollment count in descending order.
    ///
    /// SQL:
    /// SELECT s.City, COUNT(*)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.IsActive = 1
    /// GROUP BY s.City
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<object> Challenge04_CitiesAndActiveEnrollmentCounts() {
        return Students
            .Join(Enrollments, s => s.Id, e => e.StudentId, (s, e) => new { s, e })
            .Where(se => se.e.IsActive)
            .GroupBy(se => se.s.City)
            .OrderByDescending(g => g.Count())
            .Select(g => new { City = g.Key, Count = g.Count() });
    }

    private static NotImplementedException NotImplemented(string methodName)
    {
        return new NotImplementedException(
            $"Complete method {methodName} in Exercises/LinqExercises.cs and run the command again.");
    }
}
