using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniNetflix.Data;
using MiniNetflix.Models;

[Authorize(Roles = "User")]
public class FavoritesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public FavoritesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> MyFavorites()
    {
        var user = await _userManager.GetUserAsync(User);

        var favorites = _context.Favorites
            .Where(f => f.UserId == user.Id)
            .Select(f => f.Movie)
            .ToList();

        return View(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int movieId)
    {
        var user = await _userManager.GetUserAsync(User);

        var favorite = _context.Favorites
            .FirstOrDefault(f => f.MovieId == movieId && f.UserId == user.Id);

        if (favorite == null)
        {
            _context.Favorites.Add(new Favorite
            {
                MovieId = movieId,
                UserId = user.Id
            });
        }
        else
        {
            _context.Favorites.Remove(favorite);
        }

        _context.SaveChanges();

        return Redirect(Request.Headers["Referer"].ToString());

    }
}
