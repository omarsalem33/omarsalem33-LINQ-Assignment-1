using LmsLinq.Data;

var db = LmsDb.CreateSeeded(seed: 42);
var today = new DateTime(2026, 3, 15);


// Q01
var q01 = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025 &&
        (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc <= today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Select(student => new { student.StudentNumber, student.User.FirstName, student.User.LastName, student.User.LastLoginAtUtc });
foreach (var student in q01)
    Console.WriteLine($"{student.StudentNumber}  {student.FirstName} {student.LastName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");

var q01Query =
    from student in db.StudentList
    where student.AdmissionDate.Year == 2025 &&
        (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc <= today.AddDays(-30))
    orderby student.User.LastLoginAtUtc
    select new { student.StudentNumber, student.User.FirstName, student.User.LastName, student.User.LastLoginAtUtc };
foreach (var student in q01Query)
    Console.WriteLine($"{student.StudentNumber}  {student.FirstName} {student.LastName}  last login: {student.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");

// Q02
var q02 = db.CourseList
    .Where(course => course.Code == "CS101")
    .SelectMany(course => course.Modules.OrderBy(module => module.SortOrder).Take(1))
    .SelectMany(module => module.Lessons.OrderBy(lesson => lesson.SortOrder))
    .Select(lesson => new { lesson.Title, lesson.EstimatedMinutes });
var lessonNumber = 0;
foreach (var lesson in q02)
    Console.WriteLine($"{++lessonNumber}. {lesson.Title} ({lesson.EstimatedMinutes ?? 0} min)");
Console.WriteLine($"Total: {q02.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

var q02Query =
    from course in db.CourseList
    where course.Code == "CS101"
    from module in course.Modules
    where module.SortOrder == course.Modules.Min(item => item.SortOrder)
    from lesson in module.Lessons
    orderby lesson.SortOrder
    select new { lesson.Title, lesson.EstimatedMinutes };
lessonNumber = 0;
foreach (var lesson in q02Query)
    Console.WriteLine($"{++lessonNumber}. {lesson.Title} ({lesson.EstimatedMinutes ?? 0} min)");
Console.WriteLine($"Total: {q02Query.Sum(lesson => lesson.EstimatedMinutes ?? 0)} min");

// Q03
var q03 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" &&
        !section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 1))
    .OrderBy(section => section.SectionCode)
    .Select(section => new { section.SectionCode, section.Course.Title, section.Capacity });
foreach (var section in q03)
    Console.WriteLine($"{section.SectionCode}  {section.Title}  (capacity {section.Capacity})");

// Q04
var q04 = db.InstructorList
    .Where(instructor => instructor.Department.Code == "SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => new { instructor.HireDate, instructor.User.FirstName, instructor.User.LastName, instructor.AcademicTitle });
foreach (var instructor in q04)
    Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd}  {instructor.FirstName} {instructor.LastName}, {instructor.AcademicTitle}");

// Q05
var q05 = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202500108" &&
        enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == "2026-SPRING")
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot => "SMTWRF".IndexOf(slot.DayCode))
    .ThenBy(slot => slot.StartTime)
    .Select(slot => new { slot.DayCode, slot.StartTime, slot.EndTime, slot.Section.Course.Code, slot.Section.Course.Title, slot.Section.Location });
foreach (var slot in q05)
    Console.WriteLine($"{slot.DayCode} {slot.StartTime:HH:mm}-{slot.EndTime:HH:mm}  {slot.Code} {slot.Title}  @ {slot.Location ?? "TBD"}");

// Q06
var q06 = db.SectionInstructorList
    .Where(assignment => assignment.Instructor.EmployeeNumber == "EMP-2015-1000" &&
        assignment.Section.Term.TermCode == "2026-SPRING")
    .Select(assignment => new {
        assignment.Section.SectionCode, assignment.Section.Capacity,
        Enrolled = assignment.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1),
        Waitlist = assignment.Section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4)
    })
    .Select(section => new { section.SectionCode, section.Capacity, section.Enrolled, section.Waitlist,
        Fill = section.Capacity == 0 ? 0 : 100.0 * section.Enrolled / section.Capacity })
    .OrderByDescending(section => section.Fill);
foreach (var section in q06)
    Console.WriteLine($"{section.SectionCode}  {section.Enrolled}/{section.Capacity} ({section.Fill:F0}%)  waitlist {section.Waitlist}");

// Q07
var q07 = db.PaymentMethodList
    .Select(method => new { method.Name, Total = method.Payments.Sum(payment => payment.Amount),
        Largest = method.Payments.Select(payment => (decimal?)payment.Amount).Max() ?? 0m })
    .OrderByDescending(method => method.Total);
foreach (var method in q07)
    Console.WriteLine($"{method.Name}    {method.Total:N0} EGP   largest {method.Largest:N0}");

// Q08
var q08 = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments.Any(assignment => assignment.Section.Term.TermCode == "2026-SPRING"))
    .OrderByDescending(instructor => instructor.Department.Code)
    .ThenBy(instructor => instructor.User.LastName)
    .Select(instructor => new { instructor.Department.Code, instructor.User.FirstName, instructor.User.LastName, instructor.AcademicTitle });
foreach (var instructor in q08)
    Console.WriteLine($"{instructor.Code}  {instructor.FirstName} {instructor.LastName} ({instructor.AcademicTitle})");

// Q09
var searchResults = db.CourseList
    .Where(course => course.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
    .Select(course => new { Kind = "Course", course.Code, Name = course.Title })
    .Concat(db.ProgramList.Where(program => program.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
        .Select(program => new { Kind = "Program", program.Code, program.Name }))
    .Concat(db.DepartmentList.Where(department => department.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
        .Select(department => new { Kind = "Department", department.Code, department.Name }));
Console.WriteLine($"{searchResults.Count()} results; Courses tab:");
var q09 = searchResults.Where(result => result.Kind == "Course").Select(result => new { result.Code, result.Name });
foreach (var course in q09)
    Console.WriteLine($"{course.Code} {course.Name}");

// Q10
var q10 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING" &&
        section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) < section.Capacity)
    .Select(section => new { section.SectionCode, Next = section.Enrollments
        .Where(enrollment => enrollment.EnrollmentStatusId == 4)
        .OrderBy(enrollment => enrollment.WaitlistPosition)
        .FirstOrDefault() })
    .Where(section => section.Next != null);
foreach (var section in q10)
    Console.WriteLine($"{section.SectionCode}: promote {section.Next!.Student.StudentNumber} (waitlist #{section.Next.WaitlistPosition})");

// Q11
var q11 = db.EnrollmentList
    .Where(enrollment => enrollment.Section.SectionCode == "CS101-T6-S1" && enrollment.EnrollmentStatusId == 1)
    .OrderBy(enrollment => enrollment.Student.User.LastName)
    .ThenBy(enrollment => enrollment.Student.User.FirstName)
    .Skip(10).Take(10)
    .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");
Console.WriteLine(string.Join(" | ", q11));

// Q12
var q12 = db.InvoiceList
    .Where(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014")
    .Select(invoice => new { invoice.Items, invoice.TotalAmount, invoice.PaidAmount,
        Remaining = invoice.TotalAmount - invoice.PaidAmount });
foreach (var invoice in q12)
{
    foreach (var item in invoice.Items)
        Console.WriteLine($"{item.Description,-35} {item.LineAmount ?? item.Quantity * item.UnitPrice}");
    Console.WriteLine($"Total {invoice.TotalAmount}  Paid {invoice.PaidAmount}  Remaining {invoice.Remaining}");
}

// Q13
var q13 = db.InvoiceList
    .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
    .Select(invoice => invoice.Student.User.Email)
    .Distinct()
    .OrderBy(email => email)
    .Chunk(100);
foreach (var batch in q13)
    Console.WriteLine($"batch of {batch.Length}: {batch.First()} .. {batch.Last()}");

// Q14
var advisorStudent = db.StudentList.FirstOrDefault(student => student.StudentNumber == "S202400059");
var membership = advisorStudent?.Memberships.FirstOrDefault(item => item.IsActive);
var passed = advisorStudent?.Enrollments
    .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
    .GroupBy(enrollment => enrollment.Section.CourseId)
    .ToDictionary(group => group.Key, group => group.Max(enrollment => enrollment.FinalScore!.Value))
    ?? new Dictionary<int, decimal>();
var q14 = (membership?.Program.ProgramCourses ?? [])
    .Where(link => link.Course.IsActive && !passed.ContainsKey(link.CourseId) &&
        link.Course.Prerequisites.All(prerequisite =>
            passed.ContainsKey(prerequisite.PrerequisiteCourseId) &&
            passed[prerequisite.PrerequisiteCourseId] >= prerequisite.MinimumGradePercent))
    .OrderBy(link => link.Course.Code)
    .Select(link => link.Course.Code);
Console.WriteLine($"{membership?.Program.Code ?? "No program"}, passed {passed.Count} courses");
Console.WriteLine(string.Join(", ", q14));

// Q15
var q15 = db.EnrollmentList
    .Where(enrollment => enrollment.EnrollmentStatusId == 1 &&
        enrollment.Section.Term.TermCode == "2026-SPRING" && enrollment.Student.CurrentGpa < 2m &&
        enrollment.AttendanceRecords.Any(record => record.AttendanceStatus.Code == "ABSENT"))

    .Select(enrollment => new { enrollment.Student.StudentNumber, enrollment.Student.CurrentGpa, enrollment.Section.Course.Code });
foreach (var item in q15)
    Console.WriteLine($"{item.StudentNumber} {item.CurrentGpa:F2}  {item.Code}");

// Q16
var q16 = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" &&
        enrollment.Section.AttendanceSessions.Count > 0 &&
        enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count &&
        enrollment.AttendanceRecords.All(record => record.AttendanceStatus.CountsAsPresent && record.MinutesLate == 0 &&
            record.AttendanceStatus.Code != "LATE"))

    .Select(enrollment => new { enrollment.Student.StudentNumber, enrollment.Section.Course.Code,
        Sessions = enrollment.AttendanceRecords.Count });
foreach (var item in q16)
    Console.WriteLine($"{item.StudentNumber}  {item.Code}  ({item.Sessions} sessions)");

// Q17
var q17 = db.StudentList
    .Where(student => student.CurrentGpa < 2m &&
        student.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == "2026-SPRING"))
    .Select(student => new { student.StudentNumber, student.CurrentGpa,
        Debt = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount) })
    .Where(student => student.Debt > 0)
    .OrderBy(student => student.CurrentGpa)
    .ThenByDescending(student => student.Debt);
foreach (var student in q17)
    Console.WriteLine($"{student.StudentNumber}  GPA {student.CurrentGpa:F2}  owes {student.Debt}");

// Q18
var q18 = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" && enrollment.FinalScore.HasValue)
    .GroupBy(enrollment => enrollment.Section.Course.Code)
    .Select(group => new { Code = group.Key, Average = group.Average(enrollment => enrollment.FinalScore!.Value),
        Min = group.Min(enrollment => enrollment.FinalScore!.Value), Max = group.Max(enrollment => enrollment.FinalScore!.Value) })
    .OrderBy(course => course.Average).Take(5);
foreach (var course in q18)
    Console.WriteLine($"{course.Code}  avg {course.Average:F2}  min {course.Min:F2}  max {course.Max:F2}");

// Q19
var q19 = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178" && enrollment.FinalGrade != null)
    .OrderBy(enrollment => enrollment.Section.Term.StartDate)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .Select(enrollment => new { enrollment.Section.Term.TermCode, enrollment.Section.Course.Code,
        enrollment.FinalGrade, enrollment.Section.Course.CreditHours,
        Passed = enrollment.FinalScore >= enrollment.Section.Course.PassingScore });
foreach (var item in q19)
    Console.WriteLine($"{item.TermCode}    {item.Code}  {item.FinalGrade}   {item.CreditHours}h");
Console.WriteLine($"Credits earned: {q19.Where(item => item.Passed).Sum(item => item.CreditHours)}");
Console.WriteLine($"Last term: {q19.Select(item => item.TermCode).LastOrDefault() ?? "none"}");

// Q20
var q20 = db.SectionList
    .Where(section => section.Term.TermCode == "2026-SPRING")
    .GroupBy(section => section.Course.Code)
    .Where(group => group.All(section => section.Capacity > 0 &&
        section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) >= 0.8m * section.Capacity) &&
        group.Any(section => section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)))
    .Select(group => new { Code = group.Key, Sections = group.Count() });
foreach (var course in q20)
    Console.WriteLine($"{course.Code}: {course.Sections} sections");

