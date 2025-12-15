define(["app", "js/personalistMaintain/personalistMaintainView", "js/personalistMaintain/personalistMaintainModel"], function (app, personalistMaintainView) {

    //定义点击按钮
    var bindings = [{
        element: '.contact-add-link',
        event: 'click',
        handler: GetMaintenanceSheet_Car
    },
    {
        element: '.batch-checkbox',
        event: 'change',
        handler: handleCheckboxChange
    },
    {
        element: '.batch-close-btn',
        event: 'click',
        handler: handleBatchClose
    },
    {
        element: '.select-all-btn',
        event: 'click',
        handler: handleSelectAll
    }
    ];

    //设置DOm7
    var $$ = Dom7;
    var lastQuery = null; // 记录上次的查询参数，便于刷新列表
    var pageAfterInBound = false; // 防止重复绑定页面事件

    //初始化
    function init(query) {
        //console.log("维护单初始化");
        console.log("当前登录用户:" + query.UserID);
        console.log("接收传值客户名称:" + query.CostomerName);
        console.log("接收传值维护级别:" + query.Maintainlevel);
        console.log("接收传值当天时间:" + query.Sameday);
        // 记录查询参数
        lastQuery = query;

        //调用事件
        var Personas = GetMaintenanceSheet_Car(query.CostomerName, query.Maintainlevel, query.Sameday, query.UserID);//绑定model实体
        var XJUserInfo = GetXJUserInfo(query.CostomerName);

        personalistMaintainView.render({
            model: JSON.parse(Personas),
            bindings: bindings,//调用点击事件
            CostomerName: query.CostomerName,//维护单置顶：客户名称
            phone: JSON.parse(XJUserInfo),
            Sameday: query.Sameday,
        });
        // 搜索条件
        var searchbar = app.f7.searchbar.create({
            el: '.searchbar',
            searchContainer: '.personalistMaintain',
            searchIn: '.item-title',
            on: {
                search(sb, query, previousQuery) {
                    console.log("搜索条件" + query, previousQuery);
                }
            },
        });

        // 延迟绑定复选框事件，确保DOM已渲染（按钮点击事件已通过 bindings 绑定）
        setTimeout(function () {
            bindCheckboxEvents();
            updateSelectAllButton();
        }, 100);

        // 返回列表后如需刷新，监听页面进入事件（保证只绑定一次）
        if (!pageAfterInBound) {
            pageAfterInBound = true;
            app.f7.on('pageAfterIn', function (page) {
                if (page.name === 'personalistMaintain' && sessionStorage.getItem('needRefreshPersonalistMaintain') === '1') {
                    sessionStorage.removeItem('needRefreshPersonalistMaintain');
                    console.log("检测到需要刷新列表，重新加载数据");
                    refreshList();
                }
            });
        }
    }

    // 刷新列表数据并重新绑定事件
    function refreshList() {
        if (!lastQuery) return;
        var Personas = GetMaintenanceSheet_Car(lastQuery.CostomerName, lastQuery.Maintainlevel, lastQuery.Sameday, lastQuery.UserID);
        var XJUserInfo = GetXJUserInfo(lastQuery.CostomerName);
        personalistMaintainView.render({
            model: JSON.parse(Personas),
            bindings: bindings,
            CostomerName: lastQuery.CostomerName,
            phone: JSON.parse(XJUserInfo),
            Sameday: lastQuery.Sameday,
        });
        setTimeout(function () {
            bindCheckboxEvents();
            updateSelectAllButton();
        }, 50);
    }

    //获取客户下维护任务列表事件
    function GetMaintenanceSheet_Car(CostomerName, Maintainlevel, Sameday, UserID) {
        //console.log("进入-获取维护单车辆");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintenanceSheet_Car?CostomerName=' + CostomerName + "&Maintainlevel=" + Maintainlevel + "&Sameday=" + Sameday + "&UserID=" + UserID;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("测试返回值:" + data);
                GetValue = data;
            }
        });
        //console.log("得到维护车辆列表:" + GetValue);
        return GetValue;

    }

    //获取巡检用户信息-维护单置顶栏信息
    function GetXJUserInfo(CostomerName) {
        //F7跨域调用接口写法
        var GetXJUserInfo = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetXJUserInfo?CostomerName=' + CostomerName;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("测试返回值:" + data);
                GetXJUserInfo = data;
            }
        });
        //console.log("得到-置顶栏:" + GetXJUserInfo);
        return GetXJUserInfo;

    }

    // 处理复选框变化事件
    function handleCheckboxChange() {
        updateBatchCloseButton();
        updateSelectAllButton();
    }

    // 更新批量结单按钮显示状态
    function updateBatchCloseButton() {
        var checkedBoxes = $$('.batch-checkbox:checked');
        var batchBtn = $$('#batchCloseBtn');
        if (checkedBoxes.length > 0) {
            batchBtn.show();
        } else {
            batchBtn.hide();
        }
    }

    // 更新全选按钮文本状态
    function updateSelectAllButton() {
        var allCheckboxes = $$('.batch-checkbox');
        var checkedBoxes = $$('.batch-checkbox:checked');
        var selectAllBtn = $$('#selectAllBtn');

        if (allCheckboxes.length === 0) {
            return;
        }

        if (checkedBoxes.length === allCheckboxes.length) {
            selectAllBtn.text('取消全选');
        } else {
            selectAllBtn.text('全选');
        }
    }

    // 处理全选按钮点击
    function handleSelectAll(e) {
        if (e) {
            e.preventDefault();
            e.stopPropagation();
        }

        var allCheckboxes = $$('.batch-checkbox');
        var checkedBoxes = $$('.batch-checkbox:checked');
        var selectAllBtn = $$('#selectAllBtn');

        if (allCheckboxes.length === 0) {
            return;
        }

        // 判断当前是否全选状态
        var isAllSelected = checkedBoxes.length === allCheckboxes.length;

        if (isAllSelected) {
            // 取消全选
            allCheckboxes.prop('checked', false);
            // 手动触发 change 事件以确保状态同步
            allCheckboxes.trigger('change');
            selectAllBtn.text('全选');
        } else {
            // 全选
            allCheckboxes.prop('checked', true);
            // 手动触发 change 事件以确保状态同步
            allCheckboxes.trigger('change');
            selectAllBtn.text('取消全选');
        }

        // 更新批量结单按钮状态
        updateBatchCloseButton();
    }

    // 绑定复选框事件（用于手动更新状态，bindings 已处理按钮点击）
    function bindCheckboxEvents() {
        // 先解绑，避免重复绑定
        $$('.batch-checkbox').off('change');

        // 重新绑定复选框 change 事件（用于更新按钮状态）
        $$('.batch-checkbox').on('change', function () {
            updateBatchCloseButton();
            updateSelectAllButton();
        });
    }

    // 处理批量结单按钮点击
    function handleBatchClose() {
        var checkedBoxes = $$('.batch-checkbox:checked');
        if (checkedBoxes.length === 0) {
            app.f7.dialog.alert("请至少选择一条记录！");
            return;
        }

        var selectedItems = [];
        checkedBoxes.each(function () {
            var $checkbox = $$(this);
            var item = {
                id: $checkbox.attr('data-id'),
                carNum: $checkbox.attr('data-carnum'),
                carNumber: $checkbox.attr('data-carnumber'),
                abnormalType: $checkbox.attr('data-abnormaltype') || '正常'
            };
            console.log("选中的车辆项:", item);
            selectedItems.push(item);
        });

        console.log("总共选中了", selectedItems.length, "辆车");
        console.log("selectedItems数组:", selectedItems);

        // 使用sessionStorage存储选中的数据，避免URL参数过长
        var selectedDataJson = JSON.stringify(selectedItems);
        console.log("JSON字符串:", selectedDataJson);

        // 存储到sessionStorage
        sessionStorage.setItem('batchMaintainSelectedCars', selectedDataJson);
        console.log("数据已存储到sessionStorage");

        var currentUrl = window.location.href;
        var urlParams = new URLSearchParams(currentUrl.split('?')[1] || '');
        var costomerName = urlParams.get('CostomerName') || '';
        var maintainlevel = urlParams.get('Maintainlevel') || '';
        var sameday = urlParams.get('Sameday') || '';
        var userID = urlParams.get('UserID') || '';

        // 只传递必要的参数，大数据通过sessionStorage传递
        var navigateUrl = '/personalistMaintainprocess_Batch/?CostomerName=' + encodeURIComponent(costomerName) +
            '&Maintainlevel=' + encodeURIComponent(maintainlevel) +
            '&Sameday=' + encodeURIComponent(sameday) +
            '&UserID=' + encodeURIComponent(userID);

        console.log("准备跳转到:", navigateUrl);
        app.mainView.router.navigate(navigateUrl);
    }

    //将数据返回
    return {
        init: init
    };
});