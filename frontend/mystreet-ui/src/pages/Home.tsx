import {
useEffect,
useState
}
from "react";


import {
testApi
}
from "../services/testService";


export default function Home(){

const [status,setStatus]
=
useState("");



useEffect(()=>{

testApi()

.then(data=>{

setStatus(
JSON.stringify(data,null,2)
);

})

.catch(()=>{

setStatus(
"API connection failed"
);

});


},[]);



return (

<div>

<h2 className="text-3xl font-bold">

Welcome to MyStreet Sneakers

</h2>


<div className="mt-5 bg-white p-5 rounded shadow">

<h3 className="font-semibold">
Backend Status
</h3>


<pre>
{status}
</pre>


</div>


</div>

);

}