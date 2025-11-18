using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace FinalProject.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        private readonly CmsContext _db;
        public ProjectController(CmsContext mdb)
        {
            _db = mdb;
        }

        //public async Task<IActionResult> MEMBER()
        //{
        //    var sql = await _db.TableMembers1111744.FromSqlRaw("SELECT * FROM TableMembers1111744").ToListAsync();
        //    return View(sql);
        //}

        //public async Task<IActionResult> NMEMBER()
        //{
        //    var sql = await _db.TableMembers1111744.FromSqlRaw("SELECT * FROM TableMembers1111744").ToListAsync();
        //    return View(sql);
        //}

        public async Task<IActionResult> MEMBER(int? page)
        {
            //設定每頁幾筆資料
            const int pageSize = 5;

            //處理頁數
            ViewBag.usersModel = GetPagedProcess(page, pageSize);

            //填入頁面資料
            return View(await _db.TableMembers1111744.Skip(pageSize * ((page ?? 1) - 1)).Take(pageSize).ToListAsync());
            
        }

        public async Task<IActionResult> NMEMBER(int? page)
        {
            //設定每頁幾筆資料
            const int pageSize = 5;

            //處理頁數
            ViewBag.usersModel = GetPagedProcess(page, pageSize);

            //填入頁面資料
            return View(await _db.TableMembers1111744.Skip(pageSize * ((page ?? 1) - 1)).Take(pageSize).ToListAsync());
            
        }
        protected IPagedList<Member> GetPagedProcess(int? page, int pageSize)
        {
            //過濾從client傳送過來有問題的頁數
            if (page.HasValue && page < 1)
            {
                return null;
            }

            //從資料庫取得資料
            var listUnpaged = GetStuffFromDatabase();
            IPagedList<Member> pagelist = listUnpaged.ToPagedList(page ?? 1, pageSize);

            //過濾從client傳送過來有問題的頁數，包含判斷有問題的頁數邏輯
            if (pagelist.PageNumber != 1 && page.HasValue && page > pagelist.PageCount)
            {
                return null;
            }
            return pagelist;
        }

        protected IQueryable<Member> GetStuffFromDatabase()
        {
            return _db.TableMembers1111744;
        }

        public IActionResult login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult login(string user, string password)
        {
            // 驗證帳號密碼
            if (user == "Owner" && password == "000000")
            {
                TempData["message"] = "管理員登入成功";
                // 帳號密碼正確，導向管理員頁面
                return RedirectToAction("MEMBER");
            }
            else if (user == "Apple" && password == "111111")
            {
                TempData["message"] = "非管理員登入成功";
                // 帳號密碼正確，導向非管理員頁面
                return RedirectToAction("NMEMBER");
            }
            else
            {
                TempData["message"] = "登入失敗";
                // 帳號密碼錯誤，顯示錯誤訊息
                ViewBag.passworderror = "帳號密碼錯誤";
                return View();
            }
        }

        public IActionResult logout()
        {
            TempData["message"] = "登出成功";
            return RedirectToAction("login");
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _db.TableMembers1111744 == null)
            {
                var msgObject = new
                {
                    statuscode = StatusCodes.Status400BadRequest,
                    error = "無效的請求，必須提供Id編號!"
                };

                return new BadRequestObjectResult(msgObject);
            }

            //以ID尋找會員資料
            var member = await _db.TableMembers1111744.FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MemberId,MemberGender,MemberName,MemberBirthday,MemberPhone")] Member member)
        {
            if (ModelState.IsValid)
            {
                if(_db.TableMembers1111744.Any(m => m.MemberId== member.MemberId))
                {
                    //如果存在相同的主鍵
                    TempData["message"] = "新增失敗，您輸入的編號已存在，請重新輸入";
                    // 返回Create
                    return RedirectToAction(nameof(Create));
                }

                _db.TableMembers1111744.Add(member);
                await _db.SaveChangesAsync();
                TempData["message"] = "會員資料創建成功";
                return RedirectToAction(nameof(MEMBER));
            }

            TempData["message"] = "會員資料創建失敗，請檢查輸入的資料";
            return View(member);
        }
    
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _db.TableMembers1111744 == null)
            {
                return NotFound();
            }

            var member = await _db.TableMembers1111744.FindAsync(id);

            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MemberId,MemberGender,MemberName,MemberBirthday,MemberPhone")] Member member)
        {
            if (id != member.MemberId)
            {
                TempData["message"] = "未找到該會員資料";
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.TableMembers1111744.Update(member);
                    await _db.SaveChangesAsync();
                    TempData["message"] = "會員資料更新成功";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MemberExists(member.MemberId))
                    {
                        TempData["message"] = "未找到該帳號";
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(MEMBER));
            }
            TempData["message"] = "更新失敗，請檢查輸入的資料";
            return View(member);
        }


        private bool MemberExists(int memberId)
        {
            return _db.TableMembers1111744.Any(e=>e.MemberId == memberId);
            //throw new NotImplementedException();
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _db.TableMembers1111744 == null)
            {
                return NotFound();
            }

            var member = await _db.TableMembers1111744.FirstOrDefaultAsync(m => m.MemberId == id);

            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_db.TableMembers1111744 == null)
            {
                TempData["message"] = "無法刪除，資料集為空";
                return Problem("Entity set 'CmsContext.Member' is null.");
            }

            var member = await _db.TableMembers1111744.FindAsync(id);

            if (member != null)
            {
                _db.TableMembers1111744.Remove(member);
                await _db.SaveChangesAsync();
                TempData["message"] = "會員資料刪除成功";
            }
            else
            {
                TempData["message"] = "未找到該會員資料";
            }

            return RedirectToAction(nameof(MEMBER));
        }


        [HttpGet]
        public async Task<IActionResult> InputQuery()
        {
            var genders = await _db.TableMembers1111744
                                  .Select(p => p.MemberGender)
                                  .Distinct()
                                  .OrderBy(g => g)
                                  .ToListAsync();

            ViewBag.Mylist = genders;
            return View();
        }

        [HttpGet]
        public IActionResult Query()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Query(string MemberName, string fName)
        {
            if (string.IsNullOrEmpty(MemberName) && string.IsNullOrEmpty(fName))
            {
                TempData["message"] = "請至少輸入一個查詢條件（姓名或性別）";
                return View(new List<Member>());
            }

            var query = _db.TableMembers1111744.AsQueryable();

            if (!string.IsNullOrEmpty(MemberName))
            {
                query = query.Where(p => p.MemberName == MemberName);
            }

            if (!string.IsNullOrEmpty(fName))
            {
                query = query.Where(p => p.MemberGender == fName);
            }

            var users = await query.OrderBy(p => p.MemberId).ToListAsync();
            TempData["message"] = users.Any() ? "查詢成功" : "未找到相關結果";
            return View(users);
        }


    }
}
