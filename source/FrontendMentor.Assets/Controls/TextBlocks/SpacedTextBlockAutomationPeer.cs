// --------------------------------------------------------------------------------
// Copyright (C) 2026 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

using System.Windows.Automation.Peers;

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     Exposes a <see cref="SpacedTextBlock" /> to UI Automation as text, the way a text block is exposed.
/// </summary>
internal sealed class SpacedTextBlockAutomationPeer : FrameworkElementAutomationPeer
{
    public SpacedTextBlockAutomationPeer(SpacedTextBlock owner) : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Text;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(SpacedTextBlock);
    }

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();

        return string.IsNullOrEmpty(name) ? ((SpacedTextBlock)Owner).PlainText : name;
    }
}