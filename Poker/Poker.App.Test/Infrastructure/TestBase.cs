using AutoMapper;

namespace Poker.App.Test.Infrastructure;

public class TestBase
{
    #region fields

    protected readonly IClock _clock;

    #endregion

    #region сtor

    protected TestBase()
    {
        _clock =  SystemClock.Instance;
    }

    #endregion
}
