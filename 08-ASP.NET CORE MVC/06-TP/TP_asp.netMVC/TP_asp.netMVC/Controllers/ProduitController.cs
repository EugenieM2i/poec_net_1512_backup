using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TP_asp.netMVC.Extensions;
using TP_asp.netMVC.Models;
using TP_asp.netMVC.ViewModels;

namespace TP_asp.netMVC.Controllers
{
    public class ProduitController : Controller
    {
        private static readonly List<Categorie> _categories = new()
        {
            new() { Id = 1, Nom = "Informatique" },
            new() { Id = 2, Nom = "Accessoires" },
            new() { Id = 3, Nom = "Périphériques" }
        };

        private static readonly List<Produit> _produits = new()
        {
            new()
            {
                Id = 1,
                Nom = "Laptop Pro",
                Description = "Ordinateur portable haute performance avec processeur Intel i7 et 16 Go de RAM",
                Prix = 1299.99m,
                QuantiteStock = 15,
                DateCreation = DateTime.UtcNow.AddDays(-30),
                CategorieId = 1,
                Categorie = _categories[0]
            },
            new()
            {
                Id = 2,
                Nom = "Souris Gaming",
                Description = "Souris optique avec capteur haute précision, 7 boutons programmables",
                Prix = 79.99m,
                QuantiteStock = 50,
                DateCreation = DateTime.UtcNow.AddDays(-15),
                CategorieId = 2,
                Categorie = _categories[1]
            },
            new()
            {
                Id = 3,
                Nom = "Clavier Mécanique",
                Description = "Clavier mécanique avec switches Cherry MX Blue, rétroéclairage RGB",
                Prix = 149.99m,
                QuantiteStock = 0,
                DateCreation = DateTime.UtcNow.AddDays(-60),
                CategorieId = 2,
                Categorie = _categories[1]
            },
            new()
            {
                Id = 4,
                Nom = "Écran 27\"",
                Description = "Écran 4K Ultra HD, 144 Hz, HDR10, temps de réponse 1ms",
                Prix = 399.99m,
                QuantiteStock = 3,
                DateCreation = DateTime.UtcNow.AddDays(-7),
                CategorieId = 3,
                Categorie = _categories[2]
            }
        };

        public IActionResult Index()
        {
            var produitsViewModel = _produits.Select(x => x.ToListItem()).ToList();
            return View(produitsViewModel);
        }

        public IActionResult Details(int id)
        {
            var produit = _produits.FirstOrDefault(x => x.Id == id);
            if(produit == null)
            {
                return NotFound();
            }

            var produitDetailsViewModel = produit.ToDetails();
            return View(produitDetailsViewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var produitFormViewModel = new ProduitFormViewModel
            {
                CategoriesSelectList = new SelectList(_categories, "Id", "Nom")
            };

            return View(produitFormViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProduitFormViewModel produitCree)
        {
            if (!ModelState.IsValid)
            {
                produitCree.CategoriesSelectList = new SelectList(_categories, "Id", "Nom");
                return View(produitCree);
            }

            var nouveauProduit = produitCree.ToModel();
            nouveauProduit.Id = _produits.Count > 0 ? _produits.Max(x => x.Id) + 1 : 1;
            nouveauProduit.DateCreation = DateTime.Now;
            nouveauProduit.Categorie = _categories.FirstOrDefault(c => c.Id == nouveauProduit.CategorieId);

            _produits.Add(nouveauProduit);

            TempData["Success"] = "Produit crée avec succès";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var produitAmodifier= _produits.FirstOrDefault(p=>p.Id == id);
            if (produitAmodifier == null)
            {
                return NotFound();
            }

            var produitAmodifierViewModel = produitAmodifier.ToFormViewModel();
            produitAmodifierViewModel.CategoriesSelectList = new SelectList(_categories, "Id", "Nom", produitAmodifier.CategorieId);

            return View(produitAmodifierViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProduitFormViewModel produitModifie)
        {
            if (!ModelState.IsValid)
            {
                //ce qui nous permet de selectionner.
                produitModifie.CategoriesSelectList = new SelectList(_categories, "Id", "Nom", produitModifie.CategorieId);
                return View(produitModifie);
            }

            var produitEnBase = _produits.FirstOrDefault(p => p.Id == id);

            if (produitEnBase == null)
            {
                return NotFound();
            }

            var index = _produits.FindIndex(p => p.Id == id);

            var produit = produitModifie.ToModel();

            produit.Id = id;
            produit.DateCreation = produitEnBase.DateCreation;
            produit.Categorie = _categories.FirstOrDefault(c => c.Id == produit.CategorieId);

            _produits[index] = produit;

            TempData["Success"] = "Produit modifié avec succès !";
            return RedirectToAction("Index");
        
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var produit = _produits.FirstOrDefault(p => p.Id == id);

            if (produit == null)
            {
                return NotFound();
            }

            _produits.RemoveAll(p => p.Id == id);

            TempData["Success"] = "Produit supprimé avec succès !";
            return RedirectToAction("Index");
        }

    }
}
