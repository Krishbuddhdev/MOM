$content = @'
@model List<MOM.Models.StaffModel>

<style>
    :root {
        --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        --secondary-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
        --success-gradient: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
        --warning-gradient: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
        --danger-gradient: linear-gradient(135deg, #ff6b6b 0%, #ee5a6f 100%);
        --dark-bg: #0f1419;
        --card-bg: #1a1f2e;
        --sidebar-bg: #141824;
        --text-primary: #e4e6eb;
        --text-secondary: #8b92a8;
        --border-color: #2a2f3f;
        --hover-bg: #252b3d;
    }

    /* Animated Background */
    .animated-bg-container::before {
        content: '';
        position: fixed;
        top: -50%;
        left: -50%;
        width: 200%;
        height: 200%;
        background: radial-gradient(circle, rgba(102, 126, 234, 0.1) 0%, transparent 50%);
        animation: rotate 20s linear infinite;
        pointer-events: none;
        z-index: 0;
    }

    @@keyframes rotate {
        0% { transform: rotate(0deg); }
        100% { transform: rotate(360deg); }
    }
    
    .staff-list-content {
        position: relative;
        z-index: 1;
        max-width: 1600px;
        margin: 0 auto;
    }

    /* Page Header */
    .page-header {
        margin-bottom: 35px;
    }

    .page-title {
        font-size: 32px;
        font-weight: 800;
        margin-bottom: 8px;
        background: var(--primary-gradient);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        background-clip: text;
    }

    .page-subtitle {
        font-size: 14px;
        color: var(--text-secondary);
        margin-bottom: 15px;
    }

    .breadcrumb {
        display: flex;
        gap: 8px;
        align-items: center;
        font-size: 14px;
        color: var(--text-secondary);
        margin-top: 10px;
    }

    .breadcrumb a {
        color: var(--text-secondary);
        text-decoration: none;
        transition: color 0.3s ease;
        display: flex;
        align-items: center;
        gap: 5px;
    }

    .breadcrumb a:hover {
        color: #667eea;
    }

    /* Action Bar */
    .action-bar {
        background: rgba(26, 31, 46, 0.6);
        backdrop-filter: blur(20px);
        border: 1px solid var(--border-color);
        border-radius: 20px;
        padding: 25px 30px;
        margin-bottom: 25px;
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 20px;
        flex-wrap: wrap;
    }

    .search-container {
        display: flex;
        gap: 12px;
        flex: 1;
        max-width: 600px;
        align-items: center;
    }

    .search-box {
        position: relative;
        flex: 1;
    }

    .search-box input {
        width: 100%;
        padding: 12px 20px 12px 45px;
        background: var(--sidebar-bg);
        border: 1px solid var(--border-color);
        border-radius: 12px;
        color: var(--text-primary);
        font-size: 14px;
        transition: all 0.3s ease;
    }

    .search-box input:focus {
        outline: none;
        border-color: #667eea;
        box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
    }

    .search-icon {
        position: absolute;
        left: 16px;
        top: 50%;
        transform: translateY(-50%);
        color: var(--text-secondary);
        font-size: 16px;
    }

    .btn {
        padding: 10px 20px;
        border: none;
        border-radius: 10px;
        font-size: 14px;
        font-weight: 600;
        cursor: pointer;
        transition: all 0.3s ease;
        display: inline-flex;
        align-items: center;
        gap: 8px;
        text-decoration: none;
    }

    .btn-search {
        background: var(--primary-gradient);
        color: white;
    }

    .btn-clear {
        background: rgba(139, 146, 168, 0.1);
        color: var(--text-secondary);
        border: 1px solid var(--border-color);
    }

    .btn-primary {
        background: var(--primary-gradient);
        color: white;
        box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
    }

    .btn-primary:hover {
        transform: translateY(-2px);
        box-shadow: 0 6px 16px rgba(102, 126, 234, 0.4);
    }

    .total-count {
        color: var(--text-secondary);
        font-size: 14px;
    }

    .total-count strong {
        color: var(--text-primary);
    }

    /* Card */
    .card {
        background: rgba(26, 31, 46, 0.6);
        backdrop-filter: blur(20px);
        border: 1px solid var(--border-color);
        border-radius: 20px;
        overflow: hidden;
        transition: all 0.3s ease;
    }

    .card:hover {
        border-color: rgba(102, 126, 234, 0.3);
        box-shadow: 0 20px 40px rgba(0, 0, 0, 0.3);
    }

    .card-header {
        padding: 25px 30px;
        border-bottom: 1px solid var(--border-color);
        background: rgba(102, 126, 234, 0.05);
        display: flex;
        align-items: center;
        gap: 12px;
    }

    .card-header i {
        font-size: 22px;
        color: #667eea;
    }

    .card-title {
        font-size: 20px;
        font-weight: 700;
        color: var(--text-primary);
        margin: 0;
    }

    /* Table */
    .table-container {
        overflow-x: auto;
    }

    table {
        width: 100%;
        border-collapse: separate;
        border-spacing: 0;
    }

    thead {
        background: rgba(102, 126, 234, 0.1);
    }

    thead th {
        padding: 18px 20px;
        text-align: left;
        font-weight: 700;
        font-size: 13px;
        text-transform: uppercase;
        letter-spacing: 0.5px;
        color: var(--text-primary);
        border-bottom: 2px solid var(--border-color);
    }

    tbody tr {
        transition: all 0.3s ease;
        border-bottom: 1px solid var(--border-color);
    }

    tbody tr:hover {
        background: rgba(102, 126, 234, 0.05);
    }

    tbody td {
        padding: 20px;
        color: var(--text-secondary);
        font-size: 14px;
        vertical-align: middle;
    }

    .staff-name {
        color: var(--text-primary);
        font-weight: 600;
        display: flex;
        align-items: center;
        gap: 10px;
    }

    .staff-avatar {
        width: 32px;
        height: 32px;
        background: var(--primary-gradient);
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        color: white;
        font-weight: 700;
        font-size: 12px;
    }

    .dept-badge {
        padding: 4px 10px;
        background: rgba(102, 126, 234, 0.1);
        color: #667eea;
        border: 1px solid rgba(102, 126, 234, 0.2);
        border-radius: 6px;
        font-size: 12px;
        font-weight: 600;
    }

    /* Action Icons */
    .action-icons {
        display: flex;
        gap: 8px;
        justify-content: flex-end;
    }

    .icon-btn {
        width: 35px;
        height: 35px;
        border: none;
        background: transparent;
        border-radius: 8px;
        cursor: pointer;
        display: flex;
        align-items: center;
        justify-content: center;
        transition: all 0.3s ease;
        font-size: 16px;
        text-decoration: none;
    }

    .icon-btn.edit {
        color: #fee140;
    }

    .icon-btn.edit:hover {
        background: rgba(254, 225, 64, 0.15);
    }

    .icon-btn.delete {
        color: #ff6b6b;
    }

    .icon-btn.delete:hover {
        background: rgba(255, 107, 107, 0.15);
    }
</style>

<div class="staff-list-content animated-bg-container">
    <div class="page-header">
        <h1 class="page-title">Staff Members</h1>
        <p class="page-subtitle">Manage administrative and departmental staff access</p>
        <div class="breadcrumb">
            <a asp-controller="Home" asp-action="Index"><i class="bi bi-house-door"></i> Home</a>
            <span>/</span>
            <span>Staff</span>
        </div>
    </div>

    <!-- Action Bar -->
    <div class="action-bar">
        <div class="search-container">
            <div class="search-box">
                <i class="bi bi-search search-icon"></i>
                <input type="text" placeholder="Search staff by name, email, or department..." id="searchInput">
            </div>
            <button class="btn btn-search" onclick="searchStaff()">
                Search
            </button>
            <button class="btn btn-clear" onclick="clearSearch()">
                Clear
            </button>
        </div>
        <div class="action-buttons">
            <a class="btn btn-primary" asp-controller="Staff" asp-action="StaffAddEdit">
                <i class="bi bi-person-plus-fill"></i>
                Add Staff
            </a>
        </div>
        <div class="total-count">
            Total Staff: <strong>@(Model != null ? Model.Count() : 0)</strong>
        </div>
    </div>

    @if (TempData["successMessage"] != null)
    {
        <div class="alert alert-success">
            <i class="bi bi-check-circle-fill"></i>
            <div>@TempData["successMessage"]</div>
        </div>
    }
    @if (TempData["deleteMessage"] != null)
    {
        <div class="alert alert-danger">
            <i class="bi bi-trash-fill"></i>
            <div>@TempData["deleteMessage"]</div>
        </div>
    }
    @if (TempData["ErrorMessage"] != null)
    {
        <div class="alert alert-danger">
            <i class="bi bi-exclamation-triangle-fill"></i>
            <div>@TempData["ErrorMessage"]</div>
        </div>
    }

    <!-- Card with Table -->
    <div class="card">
        <div class="card-header">
            <i class="bi bi-people-fill"></i>
            <h5 class="card-title">All Staff Directory</h5>
        </div>
        <div class="card-body" style="padding: 0;">
            <div class="table-container">
                <table>
                    <thead>
                        <tr>
                            <th>Staff Member</th>
                            <th>Department</th>
                            <th>Contact Info</th>
                            <th>Remarks</th>
                            <th style="text-align: right;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        @if(Model != null && Model.Count() > 0)
                        {
                            foreach(var item in Model)
                            {
                                <tr>
                                    <td>
                                        <div class="staff-name">
                                            <div class="staff-avatar">
                                                @(string.IsNullOrEmpty(item.StaffName) ? "?" : item.StaffName.Substring(0,1).ToUpper())
                                            </div>
                                            <span>@item.StaffName</span>
                                        </div>
                                    </td>
                                    <td><span class="dept-badge">@item.DepartmentName</span></td>
                                    <td>
                                        <div style="font-size: 13px;">
                                            <div class="mb-1"><i class="bi bi-phone me-1 text-secondary"></i> @item.MobileNo</div>
                                            <div class="text-secondary"><i class="bi bi-envelope me-1"></i> @item.EmailAddress</div>
                                        </div>
                                    </td>
                                    <td><small class="text-secondary">@(string.IsNullOrEmpty(item.Remarks) ? "-" : item.Remarks)</small></td>
                                    <td>
                                        <div class="action-icons">
                                            <a asp-action="StaffAddEdit" asp-controller="Staff" asp-route-StaffID="@item.StaffID" class="icon-btn edit" title="Edit">
                                                <i class="bi bi-pencil-fill"></i>
                                            </a>
                                            <a asp-action="StaffDelete" asp-controller="Staff" asp-route-StaffID="@item.StaffID" class="icon-btn delete" title="Delete" onclick="return confirm('Are you sure you want to delete this staff member?');">
                                                <i class="bi bi-trash-fill"></i>
                                            </a>
                                        </div>
                                    </td>
                                </tr>
                            }
                        }
                        else
                        {
                            <tr>
                                <td colspan="5" style="text-align: center;">No staff members found</td>
                            </tr>
                        }
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</div>

<script>
    function searchStaff() {
        const searchTerm = document.getElementById('searchInput').value.toLowerCase();
        const rows = document.querySelectorAll('tbody tr');

        rows.forEach(row => {
            const name = row.querySelector('.staff-name span')?.textContent.toLowerCase() || '';
            const dept = row.querySelector('.dept-badge')?.textContent.toLowerCase() || '';
            const email = row.cells[2].textContent.toLowerCase();
            
            if (name.includes(searchTerm) || dept.includes(searchTerm) || email.includes(searchTerm)) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
        });
    }

    document.getElementById('searchInput').addEventListener('input', searchStaff);

    function clearSearch() {
        document.getElementById('searchInput').value = '';
        const rows = document.querySelectorAll('tbody tr');
        rows.forEach(row => {
            row.style.display = '';
        });
    }
</script>
'@
[System.IO.File]::WriteAllText('d:\MOM\MOM\Views\Staff\StaffList.cshtml', $content, [System.Text.UTF8Encoding]($false))
