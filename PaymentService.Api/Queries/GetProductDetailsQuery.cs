using System;
using System.Collections.Generic;
using System.Text;

using MediatR;

namespace ProductService.Api.Queries
{
    // Lớp này định nghĩa một thông điệp truy vấn
    // IRequest<string> nghĩa là kết quả trả về của truy vấn này sẽ là một chuỗi (string)
    public class GetProductDetailsQuery : IRequest<string>
    {
        public string ProductCode { get; set; }
    }
}
