using Dapper;
using MultiShop.Discount.Context;
using MultiShop.Discount.Dtos;

namespace MultiShop.Discount.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly DapperContext _context;

        public DiscountService(DapperContext context)
        {
            _context = context;
        }

        public async Task<List<ResultDiscountCouponDto>> GetAllDiscountCouponAsync()
        {
            string query = "SELECT * FROM Coupons";
            using var connection = _context.CreateConnection();
            var values = await connection.QueryAsync<ResultDiscountCouponDto>(query);
            return values.ToList();
        }

        public async Task<GetByIdDiscountCouponDto> GetByIdDiscountCouponAsync(int id)
        {
            string query = "SELECT * FROM Coupons WHERE CouponId = @id";
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<GetByIdDiscountCouponDto>(query, new { id });
        }

        public async Task CreateDiscountCouponAsync(CreateDiscountCouponDto createCouponDto)
        {
            string query = @"INSERT INTO Coupons (Code, Rate, IsActive, ValidDate) 
                             VALUES (@Code, @Rate, @IsActive, @ValidDate)";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, createCouponDto);
        }

        public async Task UpdateDiscountCouponAsync(UpdateDiscountCouponDto updateCouponDto)
        {
            string query = @"UPDATE Coupons 
                             SET Code = @Code, 
                                 Rate = @Rate, 
                                 IsActive = @IsActive, 
                                 ValidDate = @ValidDate 
                             WHERE CouponId = @CouponId";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, updateCouponDto);
        }

        public async Task DeleteDiscountCouponAsync(int id)
        {
            string query = "DELETE FROM Coupons WHERE CouponId = @id";
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new { id });
        }
    }
}