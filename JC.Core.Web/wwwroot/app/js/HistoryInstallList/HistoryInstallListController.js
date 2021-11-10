define(["app", "js/HistoryInstallList/HistoryInstallListView", "jquery"], function (app, HistoryInstallListView, $) {

    //定义点击
    var bindings = [

    ];

    //设置DOm7
    var $$ = Dom7;
    //var Count = 0;

    //初始化
    function init(query) {
        console.log("历史维护任务列表");
        console.log("_______________Controller______________");
        console.log("开始时间" + query.timeStart);
        console.log("结束时间" + query.timeEnd);
        var totalCarCount = GetHistoryInstallByTime(app.user.id, query.timeStart, query.timeEnd);;//查询时间段内的车辆数
        var GetMaitainList_ = GetMaitainList(app.user.id, query.timeStart, query.timeEnd);
        //console.log("列表车辆总数" + Count);
        HistoryInstallListView.render({
            model: JSON.parse(GetMaitainList_),
            bindings: bindings,//调用点击事件
            userId: app.user.id,
            //HistoryMaitainData: JSON.parse(GetMaitainList_),
            CarCount: JSON.parse(totalCarCount),
        });
    }

    //数据加载列表
    function GetMaitainList(id, timeStart, timeEnd) {
        console.log("进入历史安装数据列表加载...");
        console.log("当前用户" + id);
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'APPInstall/GetHistoryInstallList?UserID=' + id + '&timeStart=' + timeStart + "&timeEnd=" + timeEnd;
        //var ajaxUrl = app.postUrl + 'APPInstall/GetListWithPager?UserID=' + id + '&timeStart=' + timeStart + "&timeEnd=" + timeEnd;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("手机历史维护任务数据:" + JSON.parse(data));
                GetValue = data;
                //Count = JSON.parse(data).length;
            }
        });
        return GetValue;
    }

    //数据加载列表
    function GetHistoryInstallByTime(id, timeStart, timeEnd) {
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        var ajaxUrl = app.postUrl + 'APPInstall/GetHistoryInstallByTime?UserID=' + id + '&timeStart=' + timeStart + "&timeEnd=" + timeEnd;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                GetValue = data;
            }
        });
        return GetValue;
    }


    //将数据返回
    return {
        init: init
    };
});