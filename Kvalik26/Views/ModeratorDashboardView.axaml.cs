using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class ModeratorDashboardView : UserControl
{
    private readonly IServiceCatalogService _catalogService;
    private readonly IQualificationService _qualificationService;
    private readonly MasterRepository _masterRepo;
    private readonly MasterServiceRepository _masterServiceRepo;
    private readonly QualificationRequestRepository _requestRepo;

    private List<Service> _services = new();
    private List<Master> _masters = new();
    private List<QualificationRequest> _requests = new();
    private Service? _editingService = null;

    public ModeratorDashboardView(IServiceCatalogService catalogService,
        IQualificationService qualificationService,
        MasterRepository masterRepo,
        MasterServiceRepository masterServiceRepo,
        QualificationRequestRepository requestRepo)
    {
        InitializeComponent();
        _catalogService = catalogService;
        _qualificationService = qualificationService;
        _masterRepo = masterRepo;
        _masterServiceRepo = masterServiceRepo;
        _requestRepo = requestRepo;

        categoryCombo.SelectedIndex = 0;
        collectionCombo.SelectedIndex = 0;
        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        var paged = await _catalogService.GetServicesAsync(1, 100, null, true);
        _services = paged.Items.ToList();
        servicesList.ItemsSource = _services;

        _masters = (await _masterRepo.GetAllAsync()).ToList();
        mastersList.ItemsSource = _masters;

        _requests = (await _requestRepo.GetAllAsync())
            .Where(r => r.Status == "pending")
            .ToList();
        requestsList.ItemsSource = _requests;
    }

    private void ServicesList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (servicesList.SelectedItem is Service s)
        {
            _editingService = s;
            serviceNameBox.Text = s.Name;
            serviceDescBox.Text = s.Description;
            servicePriceBox.Text = s.Price.ToString();
            serviceFormTitle.Text = "Редактировать услугу";
        }
    }

    private async void DeleteServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        serviceErrorText.IsVisible = false;
        serviceSuccessText.IsVisible = false;

        if (servicesList.SelectedItem is not Service s)
        {
            serviceErrorText.Text = "Выберите услугу для удаления";
            serviceErrorText.IsVisible = true;
            return;
        }

        await _catalogService.DeleteServiceAsync(s.Id);
        serviceSuccessText.Text = $"Услуга «{s.Name}» удалена";
        serviceSuccessText.IsVisible = true;
        _editingService = null;
        serviceNameBox.Text = "";
        serviceDescBox.Text = "";
        servicePriceBox.Text = "";
        LoadDataAsync();
    }

    private void AddServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        _editingService = null;
        serviceNameBox.Text = "";
        serviceDescBox.Text = "";
        servicePriceBox.Text = "";
        categoryCombo.SelectedIndex = 0;
        collectionCombo.SelectedIndex = 0;
        serviceFormTitle.Text = "Новая услуга";
        serviceErrorText.IsVisible = false;
        serviceSuccessText.IsVisible = false;
    }

    private void EditServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        if (servicesList.SelectedItem is Service s)
        {
            _editingService = s;
            serviceNameBox.Text = s.Name;
            serviceDescBox.Text = s.Description;
            servicePriceBox.Text = s.Price.ToString();
            categoryCombo.SelectedIndex = s.CategoryId - 1;
            collectionCombo.SelectedIndex = s.CollectionId - 1;
            serviceFormTitle.Text = "Редактировать услугу";
        }
    }

    private async void SaveServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        serviceErrorText.IsVisible = false;
        serviceSuccessText.IsVisible = false;

        var name = serviceNameBox.Text?.Trim() ?? "";
        var desc = serviceDescBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            serviceErrorText.Text = "Введите название услуги";
            serviceErrorText.IsVisible = true;
            return;
        }

        if (!decimal.TryParse(servicePriceBox.Text, out var price))
        {
            serviceErrorText.Text = "Введите корректную цену";
            serviceErrorText.IsVisible = true;
            return;
        }

        if (_editingService == null)
        {
            var categoryId = categoryCombo.SelectedIndex + 1;
            var collectionId = collectionCombo.SelectedIndex + 1;
            var dto = new CreateServiceDto(name, desc, price, categoryId, collectionId);
            await _catalogService.CreateServiceAsync(dto);
            serviceSuccessText.Text = "Услуга добавлена";
        }
        else
        {
            var categoryId = categoryCombo.SelectedIndex + 1;
            var collectionId = collectionCombo.SelectedIndex + 1;
            var dto = new UpdateServiceDto(name, desc, price, categoryId, collectionId);
            await _catalogService.UpdateServiceAsync(_editingService.Id, dto);
            serviceSuccessText.Text = "Услуга обновлена";
        }

        serviceSuccessText.IsVisible = true;
        LoadDataAsync();
    }

    private async void MastersList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (mastersList.SelectedItem is Master m)
        {
            var masterServices = await _masterServiceRepo.GetByMasterIdAsync(m.Id);
            masterServicesList.ItemsSource = masterServices.ToList();

            // Заполняем комбобокс услугами для привязки
            serviceToBindCombo.ItemsSource = _services;
            serviceToBindCombo.SelectedIndex = 0;
        }
    }

    private async void BindServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        masterErrorText.IsVisible = false;
        masterSuccessText.IsVisible = false;

        if (mastersList.SelectedItem is not Master master)
        {
            masterErrorText.Text = "Выберите мастера";
            masterErrorText.IsVisible = true;
            return;
        }

        if (serviceToBindCombo.SelectedItem is not Service service)
        {
            masterErrorText.Text = "Выберите услугу для привязки";
            masterErrorText.IsVisible = true;
            return;
        }

        // Проверяем что привязка ещё не существует
        var existing = await _masterServiceRepo.GetByMasterIdAsync(master.Id);
        if (existing.Any(ms => ms.ServiceId == service.Id))
        {
            masterErrorText.Text = "Эта услуга уже привязана к мастеру";
            masterErrorText.IsVisible = true;
            return;
        }

        await _masterServiceRepo.AddAsync(new MasterService { MasterId = master.Id, ServiceId = service.Id });
        masterSuccessText.Text = $"Услуга «{service.Name}» привязана";
        masterSuccessText.IsVisible = true;

        var updated = await _masterServiceRepo.GetByMasterIdAsync(master.Id);
        masterServicesList.ItemsSource = updated.ToList();
    }

    private async void UnbindServiceButton_Click(object? sender, RoutedEventArgs e)
    {
        masterErrorText.IsVisible = false;
        masterSuccessText.IsVisible = false;

        if (mastersList.SelectedItem is not Master master)
        {
            masterErrorText.Text = "Выберите мастера";
            masterErrorText.IsVisible = true;
            return;
        }

        if (masterServicesList.SelectedItem is not MasterService ms)
        {
            masterErrorText.Text = "Выберите услугу для отвязки";
            masterErrorText.IsVisible = true;
            return;
        }

        await _masterServiceRepo.DeleteAsync(ms.Id);
        masterSuccessText.Text = "Услуга отвязана";
        masterSuccessText.IsVisible = true;

        var updated = await _masterServiceRepo.GetByMasterIdAsync(master.Id);
        masterServicesList.ItemsSource = updated.ToList();
    }

    private async void PromoteMasterButton_Click(object? sender, RoutedEventArgs e)
    {
        masterErrorText.IsVisible = false;
        masterSuccessText.IsVisible = false;

        if (mastersList.SelectedItem is not Master m)
        {
            masterErrorText.Text = "Выберите мастера";
            masterErrorText.IsVisible = true;
            return;
        }

        await _qualificationService.PromoteAsync(m.Id);
        masterSuccessText.Text = "Квалификация повышена";
        masterSuccessText.IsVisible = true;
        LoadDataAsync();
    }

    private void RequestsList_SelectionChanged(object? sender, SelectionChangedEventArgs e) { }

    private async void ApproveRequestButton_Click(object? sender, RoutedEventArgs e)
    {
        requestErrorText.IsVisible = false;
        requestSuccessText.IsVisible = false;

        if (requestsList.SelectedItem is not QualificationRequest req)
        {
            requestErrorText.Text = "Выберите заявку";
            requestErrorText.IsVisible = true;
            return;
        }

        try
        {
            await _qualificationService.PromoteAsync(req.MasterId);
        }
        catch (Exception ex)
        {
            requestErrorText.Text = ex.Message;
            requestErrorText.IsVisible = true;
            return;
        }

        req.Status = "approved";
        await _requestRepo.UpdateAsync(req);

        var updatedMaster = await _masterRepo.GetByIdAsync(req.MasterId);
        var newTitle = updatedMaster?.Qualification?.Title ?? "неизвестно";

        requestSuccessText.Text = $"Заявка одобрена. Новая квалификация: {newTitle}";
        requestSuccessText.IsVisible = true;
        LoadDataAsync();
    }

    private async void RejectRequestButton_Click(object? sender, RoutedEventArgs e)
    {
        requestErrorText.IsVisible = false;
        requestSuccessText.IsVisible = false;

        if (requestsList.SelectedItem is not QualificationRequest req)
        {
            requestErrorText.Text = "Выберите заявку";
            requestErrorText.IsVisible = true;
            return;
        }

        req.Status = "rejected";
        await _requestRepo.UpdateAsync(req);

        requestSuccessText.Text = "Заявка отклонена";
        requestSuccessText.IsVisible = true;
        LoadDataAsync();
    }
}
