define(['hbs!js/InstallStatementDetails/InstallStatementDetails'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("__________________________________________");
        console.log("进入安装页面渲染....");
        console.log("根据id得到数据:" + params.model);
        console.log("当前登录用户id:" + params.userId);
        //console.log(params.GetPartsInfoList);

        //将返回的容器html放在事件中
        $('.InstallStatementDetails').html(Template({ model: params.model, userId: params.userId, GetPartsInfoList: params.GetPartsInfoList, GetSBNameList: params.GetSBNameList }));

        bindEvents(params.bindings);

    }

    function bindEvents(bindings) {
        console.log("进入点击view");
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            console.log("点击按钮的类名:" + bindings[i].element);
        }
    }

    return {
        render: render
    };
});