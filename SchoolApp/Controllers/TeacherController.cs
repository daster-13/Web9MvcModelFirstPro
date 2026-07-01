using Microsoft.AspNetCore.Mvc;
using SchoolApp.Core;
using SchoolApp.DTO;
using SchoolApp.Services;
using Microsoft.AspNetCore.Authorization;


namespace SchoolApp.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IApplicationService _applicationService;
        public List<Error> ErrorArray { get; set; } = [];

        public TeacherController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }



        [HttpGet]
        [Authorize(Roles = "Teacher")]
        public IActionResult Index()
        {
            return View();      //εμφανιζει το dashboard
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Signup()
        {
            return View();       //εμφανίζει την σελιδα sign up
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Signup(TeacherSignupDTO teacherSignupDTO)  // το Post για να κάνει sign up
        {

            if (!ModelState.IsValid)
            {
                return View(teacherSignupDTO);    // του περναω τα data για να μην τα χάσω αν κάνω refresh
            }
            try
            {
                await _applicationService.TeacherService.SignUpUserAsync(teacherSignupDTO);
                return RedirectToAction("Index", "Home");        // se post, put , delete κάνουμε redirect για να μην γινει refresh ή back στην σελίδα και εμφανιστού δεδομένα

            }
            catch (Exception ex)
            {
                ErrorArray.Add(new Error("", ex.Message, ""));
                ViewData["ErrorArray"] = ErrorArray;
                return View(teacherSignupDTO);
            }
        }
    }
}
