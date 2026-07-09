using EPiServer.Find.Helpers;
using EPiServer.Shell.ObjectEditing;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.Properties.GoalSelector;

namespace Ericsson.Core.Tests.Blocks;

public class GlobalGoalsBlockTests : BaseTest
{
    [Test]
    public void TypeOfGoalField_ShouldHaveCorrectSelectionItems()
    {
        var expectedItems = Global.Goal.Dictionary.Select(i => new SelectItem
        {
            Value = i.Key,
            Text = i.Value
        });
        
        var globalGoalsBlock = new GlobalGoalsBlock()
        {
            Goals = new List<Goal> {new()}
        };
        var goal = globalGoalsBlock.Goals.First();
        
        // Assert selection items
        MethodHelper.VerifySelectionItems(
            goal.GetType(),
            nameof(goal.Type),
            typeof(GoalSelectionFactory),
            _extendedMetadata,
            expectedItems
        );

    }
}