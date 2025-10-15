using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.Repos;
 
 
namespace WebApplication2.Pages.BusinessService
{
    public class DashboardService : IDashboardService
{
    private readonly IUserRepository _userRepository;
    private readonly IPlantRepository _plantRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IMessageRepository _messageRepository;
 
    public DashboardService(
        IUserRepository userRepo,
        IPlantRepository plantRepo,
        IReviewRepository reviewRepo,
        IMessageRepository messageRepo)
    {
        _userRepository = userRepo;
        _plantRepository = plantRepo;
        _reviewRepository = reviewRepo;
        _messageRepository = messageRepo;
    }
 
    public async Task<(List<User> Users, List<Plant> Plants, List<Plantreview> Reviews, List<Message> Messages)> GetAllForReportAsync()
    {
        var users = await _userRepository.GetAllAsync();
        var plants = await _plantRepository.GetAllAsync();
        var reviews = await _reviewRepository.GetAllAsync();
        var messages = await _messageRepository.GetAllAsync();
 
        return (users, plants, reviews, messages);
    }
}
 
}