using BooksTomko.Data;
using BooksTomko.Models;
using BooksTomko.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BooksTomko.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookController : Controller
    {

        private readonly BooksDbContext _dbcontext;
        private IWebHostEnvironment _environment;

        public BookController(BooksDbContext dbcontext, IWebHostEnvironment environment)//Dependency Injection
        {
            _dbcontext = dbcontext;
            _environment = environment;
        }
        public IActionResult Index()
        {
            var listOfBooks = _dbcontext.Books.ToList();

            return View(listOfBooks);
        }
        [HttpGet]
        public IActionResult Create()
        {
            IEnumerable<SelectListItem> listOfCategories = _dbcontext.Categories.ToList().Select(o => new SelectListItem
            {
                Text = o.Name,
                Value = o.CategoryID.ToString()
            });
            //PROJECTION: taking an object of a certain data type and projecting it to something else.
            //ViewBag.Categories = listOfCategories;

            //ViewData["ListOfCategoriesVD"] = listOfCategories;
            BookWithCategoriesVM bookWithCategoriesVMobj = new BookWithCategoriesVM();

            bookWithCategoriesVMobj.Book = new Book();
            bookWithCategoriesVMobj.ListOfCategories = listOfCategories;

            return View(bookWithCategoriesVMobj);

        }
        [HttpPost]
        public IActionResult Create(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile imgFile)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _environment.WebRootPath;
                if (imgFile != null)
                {
                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"Images\" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);
                    }

                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images\" + imgFile.FileName;
                }


                _dbcontext.Books.Add(bookWithCategoriesVMobj.Book);
                _dbcontext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(bookWithCategoriesVMobj);
        }

        public IActionResult Edit(int id)
        {
            Book book = _dbcontext.Books.Find(id);

            IEnumerable<SelectListItem> listOfCategories = _dbcontext.Categories.ToList().Select(o => new SelectListItem
            {
                Text = o.Name,
                Value = o.CategoryID.ToString()
            });

            BookWithCategoriesVM bookWithCategoriesVM = new BookWithCategoriesVM();

            bookWithCategoriesVM.Book = book;

            bookWithCategoriesVM.ListOfCategories = listOfCategories;

            return View(bookWithCategoriesVM);

        }
        [HttpPost]
        public IActionResult Edit(BookWithCategoriesVM bookWithCategoriesVMobj, IFormFile? imgFile)
        {
            string wwwrootPath = _environment.WebRootPath;


            if (ModelState.IsValid)
            {
                if(imgFile != null)
                {
                    if (!string.IsNullOrEmpty(bookWithCategoriesVMobj.Book.ImgUrl))
                    {
                        var oldImgPath = Path.Combine(wwwrootPath, bookWithCategoriesVMobj.Book.ImgUrl.TrimStart('\\'));

                        if (System.IO.File.Exists(oldImgPath))
                        {
                            System.IO.File.Delete(oldImgPath);
                        }

                    }

                    using (var fileStream = new FileStream(Path.Combine(wwwrootPath, @"\Images\" + imgFile.FileName), FileMode.Create))
                    {
                        imgFile.CopyTo(fileStream);
                    }

                    bookWithCategoriesVMobj.Book.ImgUrl = @"\Images\" + imgFile.FileName;

                }

                _dbcontext.Books.Update(bookWithCategoriesVMobj.Book);
                _dbcontext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(bookWithCategoriesVMobj);

        }

    }
}
