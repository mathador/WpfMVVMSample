using System.Collections.Generic;
using System.Windows.Input;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

sealed partial class UserViewModel
{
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

    private ICommand mLoader = new Loader();
    public ICommand LoadDataCommand
    {
        get
        {
            if (mLoader == null)
                mLoader = new Loader();
            return mLoader;
        }
        set => mLoader = value;
    }
}
