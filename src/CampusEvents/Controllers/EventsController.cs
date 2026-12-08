using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public EventsController(ApplicationDbContext context, TimeProvider timeProvider)
	{
		_context = context;
		_timeProvider = timeProvider;
	}

	public async Task<IActionResult> Index()
	{
		var now = _timeProvider.GetLocalNow().DateTime;

		var upcomingEvents = await _context.Events
			.AsNoTracking()
			.Include(eventItem => eventItem.Category)
			.Where(eventItem => eventItem.Status == EventStatus.Published && eventItem.StartDateTime > now)
			.OrderBy(eventItem => eventItem.StartDateTime)
			.ThenBy(eventItem => eventItem.Id)
			.ToListAsync();

		return View(upcomingEvents);
	}

	public async Task<IActionResult> Details(int id)
	{
		var eventItem = await _context.Events
			.AsNoTracking()
			.Include(item => item.Category)
			.Include(item => item.Organizer)
			.SingleOrDefaultAsync(item => item.Id == id && item.Status == EventStatus.Published);

		if (eventItem is null)
		{
			Response.StatusCode = StatusCodes.Status404NotFound;
			return View("EventNotFound", id);
		}

		return View(eventItem);
	}
}