using QLCT.DataAccess;
using QLCT.Models;

namespace QLCT.BusinessLogic
{
    /// <summary>
    /// BLL cho ??n v? hành chính
    /// </summary>
    public class DonViBLL
    {
        private readonly DonViDAL _dal = new();

        public List<DonVi> GetAll() => _dal.GetAll();

        public List<DonVi> GetByCapHanhChinh(int hanhChinhID) => _dal.GetByCapHanhChinh(hanhChinhID);

        public List<DonVi> GetByTructhuoc(int tructhuocID) => _dal.GetByTructhuoc(tructhuocID);

        public DonVi? GetById(int id) => _dal.GetById(id);

        public List<DonVi> Search(string keyword) => _dal.Search(keyword);

        public (bool Success, string Message) Insert(DonVi entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên ??n v? không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm ??n v? thành công!")
                : (false, "Thêm ??n v? th?t b?i!");
        }

        public (bool Success, string Message) Update(DonVi entity)
        {
            if (entity.ID <= 0)
                return (false, "ID ??n v? không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên ??n v? không ???c ?? tr?ng!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t ??n v? thành công!")
                : (false, "C?p nh?t ??n v? th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID ??n v? không h?p l?!");

            // Ki?m tra có ??n v? con không
            var children = _dal.GetByTructhuoc(id);
            if (children.Count > 0)
                return (false, "Không th? xóa ??n v? có ??n v? con tr?c thu?c!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa ??n v? thành công!")
                : (false, "Xóa ??n v? th?t b?i!");
        }
    }

    /// <summary>
    /// BLL cho C?p hành chính
    /// </summary>
    public class CapHanhChinhBLL
    {
        private readonly CapHanhChinhDAL _dal = new();

        public List<CapHanhChinh> GetAll() => _dal.GetAll();

        public CapHanhChinh? GetById(int id) => _dal.GetById(id);

        public (bool Success, string Message) Insert(CapHanhChinh entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Ten))
                return (false, "Tên c?p hành chính không ???c ?? tr?ng!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm thành công!")
                : (false, "Thêm th?t b?i!");
        }

        public (bool Success, string Message) Update(CapHanhChinh entity)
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
    /// BLL cho H? s?
    /// </summary>
    public class HoSoBLL
    {
        private readonly HoSoDAL _dal = new();

        public List<HoSo> GetAll() => _dal.GetAll();

        public HoSo? GetById(int id) => _dal.GetById(id);

        public List<HoSo> Search(string keyword) => _dal.Search(keyword);

        public (bool Success, string Message) Insert(HoSo entity)
        {
            if (string.IsNullOrWhiteSpace(entity.HoTen))
                return (false, "H? tên không ???c ?? tr?ng!");

            if (!string.IsNullOrEmpty(entity.Email) && !IsValidEmail(entity.Email))
                return (false, "Email không h?p l?!");

            int id = _dal.Insert(entity);
            return id > 0
                ? (true, "Thêm h? s? thành công!")
                : (false, "Thêm h? s? th?t b?i!");
        }

        public (bool Success, string Message) Update(HoSo entity)
        {
            if (entity.ID <= 0)
                return (false, "ID h? s? không h?p l?!");

            if (string.IsNullOrWhiteSpace(entity.HoTen))
                return (false, "H? tên không ???c ?? tr?ng!");

            if (!string.IsNullOrEmpty(entity.Email) && !IsValidEmail(entity.Email))
                return (false, "Email không h?p l?!");

            bool result = _dal.Update(entity);
            return result
                ? (true, "C?p nh?t h? s? thành công!")
                : (false, "C?p nh?t h? s? th?t b?i!");
        }

        public (bool Success, string Message) Delete(int id)
        {
            if (id <= 0)
                return (false, "ID h? s? không h?p l?!");

            bool result = _dal.Delete(id);
            return result
                ? (true, "Xóa h? s? thành công!")
                : (false, "Xóa h? s? th?t b?i!");
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
