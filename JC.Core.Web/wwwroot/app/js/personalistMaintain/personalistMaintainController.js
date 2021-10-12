define(["app", "js/personalistMaintain/personalistMaintainView", "js/personalistMaintain/personalistMaintainModel"], function (app, personalistMaintainView) {

    //定义点击按钮
    var bindings = [{
        element: '.contact-add-link',
        event: 'click',
        handler: GetMaintenanceSheet_Car
    }
    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        //console.log("维护单初始化");
		console.log("当前登录用户:" + query.UserID);
        console.log("接收传值客户名称:" + query.CostomerName);
        console.log("接收传值维护级别:" + query.Maintainlevel);
        console.log("接收传值当天时间:" + query.Sameday);
        //调用事件
        var Personas = GetMaintenanceSheet_Car(query.CostomerName, query.Maintainlevel, query.Sameday,query.UserID);//绑定model实体
        var XJUserInfo = GetXJUserInfo(query.CostomerName);

        personalistMaintainView.render({
            model: JSON.parse(Personas),
            bindings: bindings,//调用点击事件
            CostomerName: query.CostomerName,//维护单置顶：客户名称
            phone: JSON.parse(XJUserInfo),
			Sameday:query.Sameday,
        });
		// 搜索条件
		var searchbar = app.f7.searchbar.create({
		  el: '.searchbar',
		  searchContainer: '.personalistMaintain',
		  searchIn: '.item-title',
		  on: {
		    search(sb, query, previousQuery) {
		      console.log("搜索条件"+query, previousQuery);
		    }
		  },
		  });
    }

    //获取客户下维护任务列表事件
    function GetMaintenanceSheet_Car(CostomerName, Maintainlevel, Sameday, UserID) {
        //console.log("进入-获取维护单车辆");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintenanceSheet_Car?CostomerName=' + CostomerName + "&Maintainlevel=" + Maintainlevel + "&Sameday=" + Sameday+"&UserID="+UserID;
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

    //将数据返回
    return {
        init: init
    };
});