using CVBuilder_WebOEL.Data;
using CVBuilder_WebOEL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CVBuilder_WebOEL.Controllers
{
    public class ResumeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResumeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action to show the quiz page
        public IActionResult Quiz()
        {
            return View();
        }

        // Action to process the quiz and determine personality
        [HttpPost]
        public IActionResult QuizResult(IFormCollection form)
        {
            var answers = new List<string>
            {
                form["q1"].ToString() ?? "",
                form["q2"].ToString() ?? "",
                form["q3"].ToString() ?? "",
                form["q4"].ToString() ?? "",
                form["q5"].ToString() ?? "",
                form["q6"].ToString() ?? ""
            };

            var scores = new Dictionary<string, int>
            {
                { "Professional", answers.Count(a => a == "professional") },
                { "Creative", answers.Count(a => a == "creative") },
                { "Modernist", answers.Count(a => a == "modernist") },
                { "Elegant", answers.Count(a => a == "elegant") },
                { "Impactful", answers.Count(a => a == "impactful") }
            };

            string personalityType = "Modernist";
            int maxScore = -1;

            foreach (var score in scores)
            {
                if (score.Value > maxScore)
                {
                    maxScore = score.Value;
                    personalityType = score.Key;
                }
            }

            TempData["PersonalityType"] = personalityType;
            return RedirectToAction("Create");
        }

        // This is the FIXED version that preserves TempData
        public IActionResult Create(bool useDummyData = false)
        {
            var personalityType = TempData["PersonalityType"]?.ToString();

            // After reading the value, we immediately tell it to stick around for one more request.
            // This is the key to fixing the bug.
            if (personalityType != null)
            {
                TempData.Keep("PersonalityType");
            }

            if (string.IsNullOrEmpty(personalityType))
            {
                // If they arrive here without a personality, send them back to the quiz
                return RedirectToAction("Quiz");
            }

            var resume = new ResumeData
            {
                PersonalityType = personalityType
            };

            if (useDummyData)
            {
                resume.FullName = "Momal Rana";
                resume.Email = "momal.student@iqra.edu.pk";
                resume.PhoneNumber = "0300-1234567";
                resume.LinkedInProfile = "https://linkedin.com/in/momalrana";
                resume.ProfessionalSummary = "A dedicated and enthusiastic Software Engineering student in the 4th semester with a current CGPA of 3.87. Eager to apply theoretical knowledge to real-world projects, with a strong interest in web development and software engineering. A quick learner who is passionate about building innovative solutions.";
                resume.WorkExperience = "Web Development Intern | Local Software House | Summer 2024\n" +
                                         "- Assisted the development team with frontend tasks using HTML, CSS, and JavaScript.\n" +
                                         "- Gained hands-on experience with the ASP.NET Core framework.\n\n" +
                                         "Freelance Project | E-commerce Site | 2023\n" +
                                         "- Developed a small, responsive website for a local business.";
                resume.Education = "BS in Software Engineering | Iqra University | 2023 - Present\n" +
                                   "- Current Semester: 4th\n" +
                                   "- CGPA: 3.87 / 4.0\n" +
                                   "- Relevant Coursework: Object-Oriented Programming, Data Structures, Web Programming";
                resume.Skills = "Languages: C#, HTML, CSS, JavaScript (Basic)\n" +
                                "Frameworks: ASP.NET Core (Learning)\n" +
                                "Databases: SQL Server (Basic)\n" +
                                "Tools: Visual Studio, Git";
            }

            // Pass the (possibly empty) resume model to the view
            return View(resume);
        }

        // Action to save the resume data to the database
        [HttpPost]
        public async Task<IActionResult> Create(ResumeData resume)
        {
            if (ModelState.IsValid)
            {
                _context.Resumes.Add(resume);
                await _context.SaveChangesAsync();
                return RedirectToAction("ViewResume", new { id = resume.Id });
            }
            return View(resume);
        }

        // Action to fetch and display the final resume
        public async Task<IActionResult> ViewResume(int id)
        {
            var resume = await _context.Resumes.FindAsync(id);
            if (resume == null)
            {
                return NotFound();
            }
            return View(resume);
        }
    }
}