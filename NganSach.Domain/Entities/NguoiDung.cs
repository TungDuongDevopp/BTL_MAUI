
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NganSach.Domain.ValueObjects;

namespace NganSach.Domain.Entities;

public class NguoiDung
{
    public int MaND { get; private set; }
    public string TenDangNhap { get; private set; } = null!;
    public Password MatKhau { get; private set; } = null!;
    public FullName HoTen { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public int MaQuyen { get; private set; }
    public bool TrangThai { get; private set; } = true;

    public PhanQuyen? PhanQuyen { get; private set; }

    private NguoiDung() { }

    private NguoiDung(string username, Password pass, FullName name, Email email, int maq)
    {
        TenDangNhap = username;
        MatKhau = pass;
        HoTen = name;
        Email = email;
        MaQuyen = maq;
    }

    public static NguoiDung Create(string username, string pass, string name, string email, int maq)
    {
        return new NguoiDung(
            username,
            Password.Create(pass),
            FullName.Create(name),
            Email.Create(email),
            maq
        );
    }

    public void Update(string name, string email, int maquyen)
    {
        HoTen = FullName.Create(name);
        Email = Email.Create(email);
        MaQuyen = maquyen;
    }
    public void SetHoTen(string hoTen)
    {
        HoTen = FullName.Create(hoTen);
    }

    public void SetEmail(string email)
    {
        Email = Email.Create(email);
    }

    public void SetMaQuyen(int maQuyen)
    {
        MaQuyen = maQuyen;
    }

    public void SetTrangThai(bool active) => TrangThai = active;
    public void SetMatKhau(string newPassword)
    {
        MatKhau = Password.Create(newPassword);
    }
}
