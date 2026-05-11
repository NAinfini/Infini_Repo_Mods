using REPOSuite.Core.Runtime;

namespace REPOSuite.Core.Tests.Runtime;

public sealed class RuntimeCallbackFailureTrackerTests
{
    [Fact]
    public void RecordFailureStoresPhaseHandlerExceptionAndCount()
    {
        var tracker = new RuntimeCallbackFailureTracker(capacity: 4);

        tracker.RecordFailure("OnGUI", "InfiniConfig.Draw", "InvalidOperationException", "boom");
        tracker.RecordFailure("OnGUI", "InfiniConfig.Draw", "InvalidOperationException", "boom again");

        var failures = tracker.GetRecentFailures();

        Assert.Single(failures);
        Assert.Equal("OnGUI", failures[0].Phase);
        Assert.Equal("InfiniConfig.Draw", failures[0].Handler);
        Assert.Equal("InvalidOperationException", failures[0].ExceptionType);
        Assert.Equal("boom again", failures[0].Message);
        Assert.Equal(2, failures[0].Count);
    }

    [Fact]
    public void RecordFailureKeepsMostRecentDistinctFailuresWithinCapacity()
    {
        var tracker = new RuntimeCallbackFailureTracker(capacity: 2);

        tracker.RecordFailure("Update", "A.Tick", "Exception", "first");
        tracker.RecordFailure("Update", "B.Tick", "Exception", "second");
        tracker.RecordFailure("Update", "C.Tick", "Exception", "third");

        var failures = tracker.GetRecentFailures();

        Assert.Equal(2, failures.Count);
        Assert.Equal("B.Tick", failures[0].Handler);
        Assert.Equal("C.Tick", failures[1].Handler);
    }
}
