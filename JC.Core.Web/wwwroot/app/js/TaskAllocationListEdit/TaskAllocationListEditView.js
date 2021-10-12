define(['hbs!js/TaskAllocationListEdit/TaskAllocationListEdit'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("进入编辑维修分配任务页面渲染....");
		
		
		

        //将返回的容器html放在事件中
        $('.page-content-TaskAllocationListEdit').html(Template({hk:params.hk,car:params.car,GetJFperson:params.GetJFperson}));

		bindEvents(params.bindings);
    }
	function bindEvents(bindings) {
		for (var i in bindings) {
			$(bindings[i].element).on(bindings[i].event, bindings[i].handler);
		}
	}

    return {
        render: render
    };
});