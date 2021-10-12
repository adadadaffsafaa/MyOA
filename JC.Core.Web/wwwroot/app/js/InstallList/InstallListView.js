define(['hbs!js/InstallList/InstallList'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("__________________________________________");
        console.log("进入安装任务页面渲染....");
        console.log("当前登录用户...." + params.UserID);
        console.log("客户名称...." + params.model);
        console.log("安装级别...." + params.Installlevel);
        console.log("当前时间为....:" + params.Sameday);
        console.log("xxx...." + params);

        //将返回的容器html放在事件中
        $('.InstallList').html(Template({ Sameday: params.Sameday, model: params, UserID: params.UserID }));

        bindEvents(params.bindings);
    }

    function bindEvents(bindings) {
        console.log("进入点击view");
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            console.log("安装列表的按钮:" + bindings[i].element);
        }
    }

    return {
        render: render
    };
});