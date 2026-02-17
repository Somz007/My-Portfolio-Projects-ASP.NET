using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using SLD521_FA1_10242.Models;

namespace SLD521_FA1_10242.Controllers
{
    public class FacilitatorsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Facilitators
        public ActionResult Index()
        {
            return View(db.facilitators.ToList());
        }

        // GET: Facilitators/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Facilitators facilitators = db.facilitators.Find(id);
            if (facilitators == null)
            {
                return HttpNotFound();
            }
            return View(facilitators);
        }

        // GET: Facilitators/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Facilitators/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,Address1,Address2,EmailID")] Facilitators facilitators)
        {
            if (ModelState.IsValid)
            {
                db.facilitators.Add(facilitators);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(facilitators);
        }

        // GET: Facilitators/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Facilitators facilitators = db.facilitators.Find(id);
            if (facilitators == null)
            {
                return HttpNotFound();
            }
            return View(facilitators);
        }

        // POST: Facilitators/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,FirstName,LastName,Address1,Address2,EmailID")] Facilitators facilitators)
        {
            if (ModelState.IsValid)
            {
                db.Entry(facilitators).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(facilitators);
        }

        // GET: Facilitators/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Facilitators facilitators = db.facilitators.Find(id);
            if (facilitators == null)
            {
                return HttpNotFound();
            }
            return View(facilitators);
        }

        // POST: Facilitators/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Facilitators facilitators = db.facilitators.Find(id);
            db.facilitators.Remove(facilitators);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
