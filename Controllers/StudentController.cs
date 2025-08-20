using DataBaseApproch.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DataBaseApproch.Controllers
{
    public class StudentController : Controller
    {
        StudentDatabase context = new StudentDatabase();
        // GET: Student
        public ActionResult Index()
        {
            var list = context.Students.ToList();
            return View(list);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();  
        }
        [HttpPost]
        public ActionResult Create(Student obj)
        {
            context.Students.Add(obj);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]   
        public ActionResult Edit(int id)
        {
            var data=context.Students.Where(mode=>mode.id==id).FirstOrDefault();  

            return View(data);
        }
        [HttpPost]
        public ActionResult Edit(int id,Student obj)
        {
            var data = context.Students.Where(mode => mode.id == id).FirstOrDefault();
            data.name = obj.name;
            data.Adress = obj.Adress;   
            data.Marks=obj.Marks;
            context.SaveChanges();
            return RedirectToAction("Index",obj);
        }
        
        public ActionResult Delete(int id)
        {
            var data =context.Students.Where(mode=>mode.id==id).FirstOrDefault();
             context.Students.Remove(data);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Details(int id)
        {
            var data = context.Students.Where(mode => mode.id == id).FirstOrDefault();
            return View(data);
        }
    }
}