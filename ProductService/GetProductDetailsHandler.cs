using MediatR;
using ProductService.Api.Queries; // Tham chiếu đến dự án .Api

namespace ProductService.Api.Queries
{
    public class GetProductDetailsHandler : IRequestHandler<GetProductDetailsQuery, string>
    {
        public Task<string> Handle(GetProductDetailsQuery request, CancellationToken cancellationToken)
        {
            // Trả về một kết quả giả lập để test
            return Task.FromResult($"Thông tin chi tiết cho sản phẩm: {request.ProductCode}");
        }
    }
}