define(['hbs!js/personalist/personalist'], function (Template) {
    var $ = Dom7;


    function render(params) {
		console.log("__________________________________________");
        console.log("进入维护单页面渲染....");
		console.log("当前登录用户...."+params.UserID);
		console.log("客户名称...."+params.model);
		console.log("维护级别...."+params.Maintainlevel);
		console.log("当前时间为....:"+params.Sameday);
		console.log("xxx...."+params);
		
        //将返回的容器html放在事件中
        $('.personalist').html(Template({ Sameday:params.Sameday,model: params,UserID:params.UserID}));

    }

    return {
        render: render
    };
});