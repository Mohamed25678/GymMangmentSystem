using GymMangmentSystemDemo_02.ViewModels.AnalyticViewModels;

namespace GymMangmentSystemDemo_02.Service.Contract
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticaAsync(CancellationToken ct=default);    
    }
}
