using System.Collections.Generic;

namespace dor-ctyech-mvp7.Infrastructure.Repositories.Dto.Results
{
    public class GetAllExampleRecordsResult
    {
        public IReadOnlyList<GetExampleRecordByIdResult> Records { get; set; }
    }
}
