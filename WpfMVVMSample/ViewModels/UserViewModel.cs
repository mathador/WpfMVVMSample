using System.Collections.Generic;
using System.Windows.Input;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

public sealed class UserViewModel
{
    private readonly ILogger<UserViewModel> _logger;

    public UserViewModel(ILogger<UserViewModel> logger, Loader loader)
    {
        _logger = logger;
        LoadDataCommand = loader;
    }

    public IList<User> Users { get; set; } = default!;

    private ICommand mUpdater = new Updater();
    public ICommand UpdateCommand
    {
        get => mUpdater ??= new Updater();
        set => mUpdater = value;
    }

    private ICommand mClearer = new Clearer();
    public ICommand ClearCommand
    {
        get => mClearer ??= new Clearer();
        set => mClearer = value;
    }

    public ICommand LoadDataCommand { get; set; }
}
