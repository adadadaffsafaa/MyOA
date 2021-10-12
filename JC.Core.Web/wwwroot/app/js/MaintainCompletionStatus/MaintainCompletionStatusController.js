define(["app", "js/MaintainCompletionStatus/MaintainCompletionStatusView",  "jquery"], function (app, MaintainCompletionStatusView, $) {

    //定义点击按钮
    var bindings = [

    ];

    //设置DOm7
    var $$ = Dom7;

    //初始化
    function init(query) {
        //接收传值
        console.log("已完成的维护单初始化");
        console.log("当前登录用户id:" + app.user.id);
        console.log("时间:" + query.Sameday);

        //调用事件
        var AbnormalSumList = GetAbnormalSumList(query.Sameday);//绑定model实体

        MaintainCompletionStatusView.render({
            model: JSON.parse(AbnormalSumList),//转成json格式
            Sameday: query.Sameday,//当天任务
            UserID: app.user.id,//当前登录用户id
        });

    }

    //获取异常维护单列表事件
    function GetAbnormalSumList(Sameday) {
        console.log("进入-获取已完成的维护单");
        //F7跨域调用接口写法
        var GetValue = "";
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetCompletedMaintain_GroupByXJuser?Sameday=' + Sameday + "&UserID=" + app.user.id;
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log("返回值已完成维护单客户:" + data);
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