using NUnit.Framework;

// Bật chạy song song theo class (TestFixture) cho toàn bộ bộ test (Câu 4)
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(2)]
