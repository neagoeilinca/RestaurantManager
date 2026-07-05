using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Globalization;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Models;

namespace RestaurantManager.BusinesslogicLayer
{
    public class MenuBLL
    {
        private readonly DishDAL _dishDal;
        private readonly MenuDAL _menuDal;

        public MenuBLL(DishDAL dishDal, MenuDAL menuDal)
        {
            _dishDal = dishDal;
            _menuDal = menuDal;
        }

        public Task<List<Dish>> GetAllDishesAsync() => _dishDal.GetAllAsync();
        public Task<List<Menu>> GetAllMenusAsync() => _menuDal.GetAllAsync();

        private static string RemoveDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            string normalizedString = text.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();

            foreach (char c in normalizedString)
            {
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        public async Task<(List<Dish> Dishes, List<Menu> Menus)> SearchByNameAsync(string keyword)
        {
            var kw = RemoveDiacritics(keyword.ToLower().Trim());

            var dishes = (await _dishDal.GetAllAsync())
                .Where(d => RemoveDiacritics(d.Name.ToLower()).Contains(kw))
                .ToList();

            var menus = (await _menuDal.GetAllAsync())
                .Where(m => RemoveDiacritics(m.Name.ToLower()).Contains(kw))
                .ToList();

            return (dishes, menus);
        }

        public async Task<(List<Dish> Dishes, List<Menu> Menus)> SearchByAllergenAsync(
            string allergen, bool contains)
        {
            var kw = RemoveDiacritics(allergen.ToLower().Trim());
            var allDishes = await _dishDal.GetAllAsync();
            var allMenus = await _menuDal.GetAllAsync();

            bool DishHasAllergen(Dish d)
                => d.Allergens.Any(a => RemoveDiacritics(a.Name.ToLower()).Contains(kw));

            var dishes = contains
                ? allDishes.Where(DishHasAllergen).ToList()
                : allDishes.Where(d => !DishHasAllergen(d)).ToList();

            var menus = contains
                ? allMenus.Where(m => m.Dishes.Any(DishHasAllergen)).ToList()
                : allMenus.Where(m => m.Dishes.All(d => !DishHasAllergen(d))).ToList();

            return (dishes, menus);
        }
    }
}