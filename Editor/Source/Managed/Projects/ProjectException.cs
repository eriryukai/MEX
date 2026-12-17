// Copyright (c) CreationArt. All Rights Reserved.

#nullable enable
using System;

namespace MortarEngine.Editor.Managed.Projects;

// A project could not be opened, created or saved. The message is meant for the user.
public sealed class ProjectException : Exception
{
    public ProjectException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
