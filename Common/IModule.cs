using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPlayground.Common;

public interface IModule
{
    string Name { get; }
    void Run();
}
