//using MyWebApi.Application.DTOs;
//using MyWebApi.Application.DTOs.Common;
//using MyWebApi.Application.DTOs.Students;
//using MyWebApi.Application.Interfaces;
//using MyWebApi.Domain;
//using System;
//using System.Threading.Tasks;

//namespace MyWebApi.Application.Services
//{
//    public class StudentService : IStudentService
//    {

//        private readonly IStudentRepository _studentRepo;
//        private readonly ICourseRepository _courseRepo;
//        private readonly IStudentCourseRepository _studentCourseRepo;
//        private readonly IClassRepository _classRepo;

//        public StudentService(
//            IStudentRepository studentRepo,
//            ICourseRepository courseRepo,
//            IStudentCourseRepository studentCourseRepo,
//            IClassRepository classRepo
//            )
//        {
//            _studentRepo = studentRepo;
//            _courseRepo = courseRepo;
//            _studentCourseRepo = studentCourseRepo;
//            _classRepo = classRepo;

//        }


//        public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
//        {

//            if (await _studentRepo.ExistsByEmailAsync(dto.Email))
//                throw new Exception("Email already used.");
             
//            if (await _studentRepo.ExistsByRollNumberAsync(dto.RollNumber))
//                throw new Exception("Roll number already used.");


//            // ✅ 2. Validate ClassId
//            if (dto.ClassId.HasValue && !await _classRepo.ExistsAsync(dto.ClassId.Value))
//                throw new Exception("Class not found.");


//            // ✅ 3. Validate CourseIds
//            var courseIds = dto.CourseIds?.Distinct().ToList() ?? new List<int>();
//            if (courseIds.Any())
//            {
//                var existingCourseIds = await _courseRepo.GetExistingIdsAsync(courseIds);
//                var missing = courseIds.Except(existingCourseIds).ToList();
//                if (missing.Any())
//                    throw new Exception($"Invalid CourseIds: {string.Join(',', missing)}");
//            }


//            // ✅ 4. Create student
//            var student = new Student
//            {
//                FirstName = dto.FirstName,
//                LastName = dto.LastName,
//                Gender = dto.Gender,
//                Email = dto.Email,
//                RollNumber = dto.RollNumber,
//                ClassId = dto.ClassId,
//                IsActive = dto.IsActive,
//                CreatedAt = DateTime.UtcNow
//            };

//            await _studentRepo.AddAsync(student);
//            await _studentRepo.SaveChangesAsync(); // student.StudentId now available

//            // ✅ 5. Assign courses
//            if (courseIds.Any())
//            {
//                var scList = courseIds.Select(cid => new StudentCourse
//                {
//                    StudentId = student.StudentId,
//                    CourseId = cid,
//                    EnrollmentDate = DateTime.UtcNow
//                }).ToList();

//                await _studentCourseRepo.AddRangeAsync(scList);
//                await _studentCourseRepo.SaveChangesAsync();

//            }

//            // ✅ 6. Map response DTO
//            var created = await _studentRepo.GetStudentWithCoursesAsync(student.StudentId);

//            return new StudentResponseDto
//            {
//                StudentId = created.StudentId,
//                FirstName = created.FirstName,
//                LastName = created.LastName,
//                Email = created.Email,
//                RollNumber = created.RollNumber,
//                 ClassId = created.ClassId,
//                ClassName = created.Class?.ClassName,

//                Courses = created.StudentCourses?
//                        .Select(sc => new CourseDto
//                        {
//                            CourseId = sc.CourseId,
//                            CourseName = sc.Course.CourseName
//                        }).ToList(),

//                IsActive = created.IsActive,
//                CreatedAt = created.CreatedAt
//            };

//        }

            
//        //public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
//        //{
//        //    var students = await _repo.GetAllAsync(); // returns IEnumerable<Student>

//        //    // simple projection to DTO (no AutoMapper used)
//        //    var list = students.Select(s => new StudentResponseDto
//        //    {
//        //        Id = s.Id,
//        //        FullName = s.FullName,
//        //        Email = s.Email
//        //    });

//        //    return list;
//        //}


//        //public async Task<StudentResponseDto?> GetByIdAsync(int id)
//        //{
//        //    var s = await _repo.GetByIdAsync(id);
//        //    if (s == null) return null;

//        //    return new StudentResponseDto
//        //    {
//        //        Id = s.Id,
//        //        FullName = s.FullName,
//        //        Email = s.Email
//        //    };
//        //}


//        //public async Task<StudentResponseDto?> UpdateAsync(int id, StudentUpdateDto dto)
//        //{
//        //    var student = await _repo.GetByIdAsync(id);
//        //    if (student == null) return null;

//        //    student.FullName = dto.FullName;
//        //    student.Email = dto.Email;

//        //    _repo.Update(student);                // call repository update
//        //    await _repo.SaveChangesAsync();

//        //    return new StudentResponseDto
//        //    {
//        //        Id = student.Id,
//        //        FullName = student.FullName,
//        //        Email = student.Email
//        //    };
//        //}


//        //public async Task<bool> DeleteAsync(int id)
//        //{
//        //    var student = await _repo.GetByIdAsync(id);
//        //    if (student == null) return false;

//        //    _repo.Delete(student);
//        //    await _repo.SaveChangesAsync();
//        //    return true;
//        //}


//    }
//}
