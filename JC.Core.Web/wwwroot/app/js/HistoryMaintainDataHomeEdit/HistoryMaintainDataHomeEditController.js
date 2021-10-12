define(["app", "js/HistoryMaintainDataHomeEdit/HistoryMaintainDataHomeEditView","jquery"], function (app, HistoryMaintainDataHomeEditView, $) {

    var $$ = Dom7;

    //定义点击按钮
    var bindings = [
    ];

    //初始化
    function init(query) {
		console.log("历史维护任务详情");
		console.log("_______________Controller______________");
        console.log("接收传值主键id:" + query.id);
        console.log("用户名id:" + app.user.id);

        var MaintainData = GetID_SelectMaintainData(query.id);


        HistoryMaintainDataHomeEditView.render({
            model: JSON.parse(MaintainData),//
            userId: app.user.id,
        });

    }

    //根据id获取维护单
    function GetID_SelectMaintainData(id) {
        //console.log("进入-获取单任务");
        //F7跨域调用接口写法
        var GetValue = "";//定义一个变量用来接收接口返回的结果值
        //定义变量存放拼接IP
        var ajaxUrl = app.postUrl + 'APPHistoryMaintainData/GetID_SelectHitoryMaintainData?id=' + id;
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("数据:" + JSON.parse(data));
				
                GetValue = data;
            }
        });
        //console.log("根据id获取值:" + GetValue);
        return GetValue;
    }




    //将数据返回
    return {
        init: init
    };
});