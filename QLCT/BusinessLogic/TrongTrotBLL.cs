using QLCT.DataAccess;
using QLCT.Models;

namespace QLCT.BusinessLogic
{
    /// <summary>
    /// BLL cho Vùng tr?ng
    /// </summary>
    public class VungTrongBLL
    {
        private readonly VungTrongDAL _dal = new();

        public List<VungTrong> GetAll() => _dal.GetAll();

        public VungTrong? GetById(int id) => _dal.GetById(id);

        public List<VungTrong> Search(string keyword) => _dal.Search(keyword);

        public (bool Success, string Message) Insert(VungTrong entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên vùng tr?ng không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm vùng tr?ng thành công!")
                : (false, "Thêm vùng tr?ng th?t b?i!");
        }

        public (bool Success, string Message) Update(VungTrong entity)
        {
            if (entity.ID <= 0)
                return (false, "ID vùng tr?ng không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên vùng tr?ng không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t vùng tr?ng thành công!")
                : (false, "C?p nh?t vùng tr?ng th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID vùng tr?ng không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa vùng tr?ng thành công!")
                : (false, "Xóa vùng tr?ng th?t b?i!");
        }
    }

    /// <summary>
    /// BLL cho Sinh v?t gây h?i
    /// </summary>
    public class SinhVatGayHaiBLL
    {
        private readonly SinhVatGayHaiDAL _dal = new();

        public List<SinhVatGayHai> GetAll() => _dal.GetAll();

        public SinhVatGayHai? GetById(int id) => _dal.GetById(id);

        public List<SinhVatGayHai> GetByVungTrong(int vungTrongID) => _dal.GetByVungTrong(vungTrongID);

        public List<SinhVatGayHai> Search(string keyword)
        {
            var all = _dal.GetAll();
            return all.Where(x =>
                x.Ten.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (x.MoTa != null && x.MoTa.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        public (bool Success, string Message) Insert(SinhVatGayHai entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên sinh v?t không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm sinh v?t gây h?i thành công!")
                : (false, "Thêm sinh v?t gây h?i th?t b?i!");
        }

        public (bool Success, string Message) Update(SinhVatGayHai entity)
        {
            if (entity.ID <= 0)
                return (false, "ID không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên sinh v?t không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t thành công!")
                : (false, "C?p nh?t th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa thành công!")
                : (false, "Xóa th?t b?i!");
        }
    }

    /// <summary>
    /// BLL cho ??n v? c? s?
    /// </summary>
    public class DonViCoSoBLL
    {
        private readonly DonViCoSoDAL _dal = new();

        public List<DonViCoSo> GetAll() => _dal.GetAll();

        public DonViCoSo? GetById(int id) => _dal.GetById(id);

        public List<DonViCoSo> GetByVungTrong(int vungTrongID) => _dal.GetByVungTrong(vungTrongID);

        public List<DonViCoSo> Search(string keyword) => _dal.Search(keyword);

        public (bool Success, string Message) Insert(DonViCoSo entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên ??n v? c? s? không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm ??n v? c? s? thành công!")
                : (false, "Thêm ??n v? c? s? th?t b?i!");
        }

        public (bool Success, string Message) Update(DonViCoSo entity)
        {
            if (entity.ID <= 0)
                return (false, "ID không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên ??n v? c? s? không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t thành công!")
                : (false, "C?p nh?t th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa thành công!")
                : (false, "Xóa th?t b?i!");
        }
    }

    /// <summary>
    /// BLL cho Lo?i s?n ph?m
    /// </summary>
    public class LoaiSanPhamBLL
    {
        private readonly LoaiSanPhamDAL _dal = new();

        public List<LoaiSanPham> GetAll() => _dal.GetAll();

        public (bool Success, string Message) Insert(LoaiSanPham entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên lo?i s?n ph?m không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm thành công!")
                : (false, "Thêm th?t b?i!");
        }

        public (bool Success, string Message) Update(LoaiSanPham entity)
        {
            if (entity.ID <= 0)
                return (false, "ID không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t thành công!")
                : (false, "C?p nh?t th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa thành công!")
                : (false, "Xóa th?t b?i!");
        }
    }

    /// <summary>
    /// BLL cho S?n ph?m
    /// </summary>
    public class SanPhamBLL
    {
        private readonly SanPhamDAL _dal = new();

        public List<SanPham> GetAll() => _dal.GetAll();

        public List<SanPham> GetByLoai(int loaiSanPhamID) => _dal.GetByLoai(loaiSanPhamID);

        public (bool Success, string Message) Insert(SanPham entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên s?n ph?m không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm s?n ph?m thành công!")
                : (false, "Thêm s?n ph?m th?t b?i!");
        }

        public (bool Success, string Message) Update(SanPham entity)
        {
            if (entity.ID <= 0)
                return (false, "ID không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên s?n ph?m không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t thành công!")
                : (false, "C?p nh?t th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa thành công!")
                : (false, "Xóa th?t b?i!");
        }
    }
}
