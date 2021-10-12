define(['hbs!js/HistoryMaintainDataHomeList/HistoryMaintainDataHomeList'], function (Template) {
    var $ = Dom7;

    function render(params) {
        console.log("_________________view__________________");
        console.log("历史维护任务列表-页面渲染");
        console.log("当前登录用户id:" + params.userId);


        //将返回的容器html放在事件中
        $('.HistoryMaintainDataHomeList').html(Template({ userId: params.userId,CarCount:params.CarCount,HistoryMaitainData:params.HistoryMaitainData}));

        bindEvents(params.bindings);
    }

    function bindEvents(bindings) {
        console.log("点击");
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            console.log("点击按钮的类名:" + bindings[i].element);
        }
    }

    return {
        render: render
    };
});