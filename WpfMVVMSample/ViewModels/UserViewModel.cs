using System.Collections.Generic;
using System.Windows.Input;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

public sealed partial class UserViewModel
{
    private readonly ILogger<UserViewModel> _logger;

    public UserViewModel(ILogger<UserViewModel> logger, Loader loader)
    {
        _logger = logger;
        _mLoader = loader;
    }

    public IList<User> Users { get; set; } = default!;

    private ICommand mUpdater = new Updater();
    public ICommand UpdateCommand
    {
        get
        {
            if (mUpdater == null)
                mUpdater = new Updater();
            return mUpdater;
        }
        set => mUpdater = value;
    }

    private ICommand mClearer = new Clearer();
    public ICommand ClearCommand
    {
        get
        {
            if (mClearer == null)
                mClearer = new Clearer();
            return mClearer;
        }
        set => mClearer = value;
    }

    private ICommand _mLoader;
    public ICommand LoadDataCommand
    {
        get => _mLoader;
        set => _mLoader = value;
    }
}
