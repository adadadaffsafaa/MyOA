define(["app", "js/MaintainCompletionStatusList/MaintainCompletionStatusListView", "js/MaintainCompletionStatusList/MaintainCompletionStatusListModel"], function (app, MaintainCompletionStatusListView) {

    //定义点击按钮
    var bindings = [{
        element: '.contact-add-link',
        event: 'click',
        handler: GetMaintainCompletion_Car
    }
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        console.log("已完成维护单车辆");
        console.log("当前登录用户:" + query.UserID);
        console.log("接收传值客户名称:" + query.CostomerName);
        console.log("接收传值当天时间:" + query.Sameday);
        //调用事件
        var Personas = GetMaintainCompletion_Car(query.CostomerName, query.Sameday, query.UserID);//绑定model实体
        var XJUserInfo = GetXJUserInfo(query.CostomerName);

        MaintainCompletionStatusListView.render({
            model: JSON.parse(Personas),
            bindings: bindings,//调用点击事件
            CostomerName: query.CostomerName,//维护单置顶：客户名称
            phone: JSON.parse(XJUserInfo),
            Sameday: query.Sameday,
        });
        // 搜索条件
        var searchbar = app.f7.searchbar.create({
            el: '.searchbar',
            searchContainer: '.page-content-Carlist',
            searchIn: '.item-title',
            on: {
                search(sb, query, previousQuery) {
                    console.log("搜索条件" + query, previousQuery);
                }
            },
        });
    }

    //获取客户下异常维护单列表事件
    function GetMaintainCompletion_Car(CostomerName, Sameday, UserID) {
        console.log("进入-获取" + Sameday + "已完成维护单车辆");
        //F7跨域调用接口写法
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainCompletion_Car?CostomerName=' + CostomerName + "&Sameday=" + Sameday + "&UserID=" + UserID;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("返回值已完成车辆列表:" + data);
                GetValue = data;
            }
        });
        return GetValue;

    }

    //获取巡检用户信息-维护单置顶栏信息
    function GetXJUserInfo(CostomerName) {
        //F7跨域调用接口写法
        var GetXJUserInfo = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetXJUserInfo?CostomerName=' + CostomerName;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                GetXJUserInfo = data;
            }
        });
        return GetXJUserInfo;

    }

    //将数据返回
    return {
        init: init
    };
});