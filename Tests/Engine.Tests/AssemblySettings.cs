using Xunit.Sdk;
using Xunit.v3;

// The engine keeps its loaded sequences in shared memory, so the tests run one at a time
[assembly: Parallelization(Mode = ParallelMode.None)]
